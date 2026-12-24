# CarRental Management System

AIUB final project — car rental management (Uber-style) in **C# WinForms (.NET 8)** with **SQL Server**.
Three roles: **Super Admin**, **Admin**, **Customer**. All UI is custom-painted GDI+ (no designer, no image assets except the map).

---

## 1. What is in this folder

Everything needed to open, build and run is here — no extra files, no designer files, nothing to
regenerate. Unzip, open the `.sln`, run `database.sql` in SSMS, press F5.

```
CarRentalManagement.sln          <- double-click this in Visual Studio
database.sql                     <- run this in SSMS first
README.md
CarRentalManagement/
    CarRentalManagement.csproj
    App.config                   <- the database connection string lives here
    Program.cs
    Data/
        Db.cs                    <- SQL connection + query helpers
        Account.cs  Accounts.cs  <- login model + offline seed fallback
        Users.cs                 <- sign in / add / update / delete users (SHA-256 hashed)
        Car.cs      Cars.cs      <- vehicle model + CRUD
        Trip.cs     Trips.cs     <- booking model + CRUD + status
        Money.cs    Payments.cs  <- payment model + CRUD + mark paid
    UI/
        Theme.cs  Ext.cs         <- colours, fonts, drawing helpers
        LoginScreen.cs           <- the login page (dark map, glass card, mascot car)
        DashboardScreen.cs       <- role dashboards
        FieldTextBox.cs          <- underline text field
        MascotCar.cs             <- hand-drawn red car + smoke
        Resources/map.jpg
    Forms/
        LoginForm.cs  DashboardForm.cs
        ManageForm.cs               <- the list + Add / Edit / Delete window
        Modules.cs                  <- what each window manages (users, cars, trips, payments)
        FieldForm.cs                <- the small dark form that asks for the values
```

---

## 2. Requirements on the PC

| Thing | Version |
|---|---|
| Visual Studio | 2022 or newer (VS 2026 works) with **".NET desktop development"** workload |
| .NET SDK | 8.0 or newer (the project targets `net8.0-windows` and rolls forward to a newer runtime) |
| SQL Server | Express / Developer edition + **SSMS** |
| NuGet packages | Restored automatically on build (`Microsoft.Data.SqlClient`, `System.Configuration.ConfigurationManager`) |

Nothing else to install by hand.

---

## 3. Open the project in Visual Studio

1. Copy the whole folder to your PC (e.g. `D:\Projects\CarRentalManagement`).
2. Double-click **`CarRentalManagement.sln`**.
   - If Windows asks what to open it with, pick **Visual Studio**.
   - Or open VS first → **Open a project or solution** → select the `.sln`.
3. Visual Studio restores the NuGet packages by itself. If it doesn't:
   **right-click the solution → Restore NuGet Packages**.
4. Press **Ctrl + Shift + B** (Build Solution). You should see
   `Build succeeded. 0 Errors`.
5. Press **F5** (or the green ▶ **Start** button) to run.

> If the project shows a yellow "not compatible" bar: right-click the project →
> **Properties** → *Application* → *Target framework* → choose **.NET 8.0** (or newer).

---

## 4. Database connection (the important part)

### 4.1 Create the database

1. Open **SSMS** and connect with:

   | Field | Value |
   |---|---|
   | Server name | `(local)\SQLEXPRESS` — or just `localhost` if you installed the default instance |
   | Authentication | **Windows Authentication** |
   | Database | leave empty |

2. **File → Open → File…** → pick **`database.sql`** from this folder.
3. Press **Execute** (F5). It creates the `CarRentalDB` database, all four tables
   (`Users`, `Cars`, `Trips`, `Payments`), the `vw_TripSummary` view, and inserts demo data.
4. Refresh the *Databases* node in the Object Explorer — `CarRentalDB` appears.

> The script is **re-runnable**: it drops and recreates its own tables, so running it again
> resets the demo data. Run it once per machine.

### 4.2 Point the app at your server

The app reads exactly one setting, in **`CarRentalManagement/App.config`**:

```xml
<connectionStrings>
  <add name="CarRentalDB"
       connectionString="Data Source=(local)\SQLEXPRESS;Initial Catalog=CarRentalDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout=5;"
       providerName="Microsoft.Data.SqlClient" />
</connectionStrings>
```

What each piece means:

- `Data Source` → your server name. Same text you typed into SSMS.
  - `(local)\SQLEXPRESS` → SQL Express instance
  - `localhost` → default instance
  - `.\SQLEXPRESS` → same as `(local)\SQLEXPRESS`
- `Initial Catalog` → database name, keep `CarRentalDB`.
- `Integrated Security=True` → log in with your Windows account (your SSMS setting).
  If your server instead uses a SQL login, replace it with:
  `User ID=sa;Password=YOUR_PASSWORD;`
- `TrustServerCertificate=True;Encrypt=False` → avoids the certificate error on local SQL Express.
- `Connect Timeout=5` → gives up after 5 seconds instead of hanging.

**Change it in one place only** — `App.config`. Nothing else in the code holds a connection string.
Rebuild (Ctrl+Shift+B) after editing, because VS copies `App.config` to
`bin\Debug\net8.0-windows\CarRentalManagement.dll.config` on build.

`Data/Db.cs` also carries the same `(local)\SQLEXPRESS` string as a last-resort fallback in case
the config file is missing.

> **It also fixes itself.** If the server in `App.config` does not answer, the app quietly tries
> `(local)\SQLEXPRESS`, `.\SQLEXPRESS`, `localhost\SQLEXPRESS`, `localhost`, `.` and
> `(localdb)\MSSQLLocalDB`, and uses the first one where `CarRentalDB` is reachable. So your teammate
> usually does **not** need to touch `App.config` — just run `database.sql` and press F5.

> **It can also build the database itself.** If a server answers but `CarRentalDB` is missing, the app
> connects to `master`, creates the database and runs the tables, rules, view and demo rows from
> `Data/Schema.cs`. That copy only ever adds what is missing (no `DROP`, seeds only into empty tables),
> so real data stays. `database.sql` and the two copies must be kept in step when a column changes.

### 4.3 If SQL Server is unreachable

The login screen still opens — `Data/Users.cs` falls back to the seeded accounts list so you can
demo the UI. But nothing is saved. Fix the connection string, rebuild, and the tables drive everything.

---

## 5. Demo logins

| Role | Email | Password |
|---|---|---|
| Super Admin | `sajib@gmail.com` | `admin123` |
| Super Admin | `nafisa@gmail.com` | `admin123` |
| Admin | `rafiq@gmail.com` | `admin123` |
| Admin | `mehedi@gmail.com` | `admin123` |
| Customer | `nusrat@gmail.com` | `cust1234` |

Only these two are **Super Admin**. `nusrat@gmail.com` is the one demo **Customer** — use it to show the
map page. To show a blocked login, block one from **Users & Logins**.

> Uploading this build onto an **older** `CarRentalDB` is fine: the app checks both Super Admin
> rows when the login window opens and puts a missing one back by itself, so you never have to
> re-run `database.sql` to get the second Super Admin.

> Passwords are stored as **SHA-256 hex**, never plain text — in SQL (`HASHBYTES('SHA2_256', ...)`)
> and in C# (`SHA256.HashData`). Say that out loud in the viva.

---

## 5.1 Add, edit and delete (full CRUD)

Log in, then click a module in the left rail — it opens a manager window over the dashboard:

| Rail item | What you can do there |
|---|---|
| **Users & Logins** (Super Admin) | **Add** a login (name, email, mobile, role, password), **Edit** any of it — including role, Active/Blocked and a new password — and **Delete** a login. You cannot block or delete the account you are signed in with. |
| **Ongoing Rides** (Admin) | Nothing else. The rides that are on the road right now: car, customer, route, status. |
| **Cars** | **Add** a car (plate, make, model, year, category, seats, daily rate, status), **Edit** it, **Delete** it. Deleting a car that a trip still points at is refused by SQL Server, and the message says so. |
| **Trips** / **Trip Requests** | **Add** a booking (customer email, car plate from a dropdown, pickup, drop, dates — the amount is calculated from the car's daily rate), **Edit** driver, route, dates and status, **Delete** a trip. |
| **Find a Driver** (Customer) | Every driver who is free right now, with his car and status. **Book This Driver** books the ride with him. |
| **My Trips** / **Book a Car** (Customer) | Book a car, pick a free driver from the dropdown, and cancel one of your own trips. |
| **Payments** | **Add** a payment for a trip, **Edit** amount / method / status (Paid stamps today's date), **Delete** a wrong entry. |
| **Profile** (Customer) | Change your own name, mobile and password. |

Every list has a **search box**, and <kbd>Delete</kbd> / <kbd>Enter</kbd> work on the selected row.
All writes go through the same `Data/` classes (`INSERT`, `UPDATE`, `DELETE` with parameters), so there is
no SQL text built from user input anywhere in the UI.

---

## 5.2 Self registration, drivers and the 75 / 25 split

### Register from the login page

The login page is unchanged except for one link: **Create account**, on the row above the
`LOG IN HERE` button.

| What it asks | Rule |
|---|---|
| Full name | at least 3 characters |
| Email | must look like `name@gmail.com`, and must not already exist |
| Mobile | must not already belong to another account |
| Password + repeat | at least 5 characters, both must match |

The row is written into `Users` as a **Customer** and the person goes straight to their
dashboard. Nothing else on the login page moves.

### Remember me (tick box)

There is a **Remember me** tick box under the password field on the login page.

- **Tick it once and log in**: the email **and** the password are saved to
  `%AppData%\OnTheGo\last-login.txt` and both boxes are filled next time, so you only press
  `LOG IN HERE`.
- **Leave it clear**: only the email is filled in, and the file is deleted.

The file is Base64, which stops it being readable at a glance, but it is **not encryption**.
Anyone who can open that file on that computer can read the password. It is a convenience for
this PC only; the `Users` table still keeps the real password as a SHA-256 hash.

### Drivers and the money rule

- **A Super Admin** sees everything: **Total Rides**, **Total Money** collected,
  **App Commission (25%)**, **On Trip Now**, and the list of every login.
- **An Admin is a driver.** His page shows one thing: the **Ongoing Rides** — the car, the
  customer, the route and the status. No money and no other module.
- **A Customer** picks a driver from **Find a Driver**: only Admins who are not already on a
  trip are listed as *Available*. Booking with one sets the trip to `Assigned` and that driver
  owns it; picking *Any available driver* leaves it `Requested`.

`Data/Money.cs` holds the rule in two constants (`AppCut = 0.25m`, `DriverCut = 0.75m`), and
`Data/Reports.cs` does every sum. No money number is stored in a new column, so the existing
database keeps working — no migration is needed.

**Money starts at the booking.** When a customer books a car, the app also writes the fare into
`Payments` as **Paid** (reference `BOOK-<trip id>`), because the rider pays in advance. So the
moment the booking is made, the Super Admin's **Total Money** and **App Commission (25%)** move.
Change the dates of a trip and the payment amount follows. Delete a trip and its payment row is
removed first, so SQL Server does not refuse the delete.

### The customer page (map of Dhaka)

Log in as a customer and the app opens **Call a ride**, not the admin dashboard:

1. A small map of Dhaka (Gulshan, Banani, Dhanmondi, Mirpur, Uttara, Motijheel, the Buriganga).
   The route on the map is `Gulshan 1 → Dhanmondi`.
2. Two search boxes **on top**: **From** and **To**. Type **any place of Dhaka** in them
   (Gulshan, Mirpur, Uttara, Dhanmondi, Jatrabari, Keraniganj…). While you type, a list of
   Dhaka places suggests names. The pins, the dashed route and the route card follow your two
   places.
3. The **fare comes from the two places**: the route card shows the distance, and a long ride
   across Dhaka costs more than a short ride inside one area. Two different places give two
   different prices. The price holds still while the pop up is open.
4. One button: **CALL RIDE**.
5. After **10 seconds** a pop up says **Your ride is here** with the car, the plate, the price
   and two buttons: **Accept ride** (or Enter) and **Reject**.
6. **Accept** writes the ride as `Ongoing`, with your two places and the price on the pop up,
   and the same price as a **Paid** payment, so the Super Admin sees the ride and the money.
   **Reject** changes nothing.

There is no rail and no module link on this page, so a customer cannot open the Super Admin
page. Only sajib and nafisa can.

### Session and access control

`Data/Session.cs` keeps the signed-in person while a role window is open:

- `Session.Start(account)` runs in `LoginForm.OpenDashboard` after the password check, and
  `Session.End()` runs in a `finally` block when the window closes (log out).
- `DashboardForm` checks `Session.CanOpenDashboard(account)` in its constructor and again in
  `OpenModule`. A Customer session (or no session) shows **Access denied** and the window closes.
- `CustomerForm` checks `Session.CanOpenCustomerPage(account)` the same way.

So a customer can never reach the Super Admin page, even if a form is created by mistake.

See `On-The-Go-Clickable-Code-Map.html` (click a box to see the code, the SQL and the run order)
and `On-The-Go-Environment-and-Run-Order.pdf` for the assignment environment sheet.

### The 6-step demo for the viva

1. **Register** — login page → `Create account` → make a customer, e.g. `demo@gmail.com`.
   (Or use the one demo customer, `nusrat@gmail.com` / `cust1234`.)
2. **Call for a car** — the map page → `CALL RIDE`.
3. **The car comes** — after 10 seconds the pop up shows the car and the price → `Accept ride`.
4. **Log out**, then **log in as `sajib@gmail.com` / `admin123`**.
5. **Super Admin sees the ride** — `On Trip Now` and `Total Rides` go up, and `Trips` lists
   the new row.
6. **Super Admin sees the money** — `Total Money` went up by the fare, and
   `App Commission (25%)` shows exactly a quarter of it.

Log in as `rafiq@gmail.com` / `admin123` to show the driver side: the same ride is in his
**Ongoing Rides** list, and nothing else is on his page.

### Appointing an Admin and removing a rule-breaker

- **Appoint:** Super Admin → **Users & Logins** → **Add** → Role **Admin**. That person is now a
  driver and appears on the customer's *Find a Driver* page.
- **Remove:** the same window — **Edit** → Status **Blocked** (keeps the history), or **Delete**.

---

## 5.3 Click a part in Design view to see its code (Visual Studio only)

The running app has no code button and no code window. The login page, the dashboard and the
Call a Ride page look and work the same as before.

The clickable parts live in **Visual Studio Design view**. Open a form in Design view (steps
below). The Designer file of the login page, the dashboard and the Call a Ride page holds the
page design as **real WinForms controls** in the same places as the parts on the real page. A
**single click** selects a control. A **double-click** opens its handler in the form's `.cs`
file. The comment over each handler says where the real code of that part is (file and method
names).

> Visual Studio opens code on double-click only for controls that have a default event:
> **Button**, **TextBox**, **CheckBox** and **DataGridView**. A Panel or a Label has no default
> event, so a double-click on it does nothing. For that reason every clickable part in the three
> Designer files is a Button (or a TextBox / DataGridView). Keep that rule if you add a part.

| Form | Controls you can double-click in Design view (and their handler) |
|---|---|
| `LoginForm.cs` | `btnMode` (Use mobile, `hotMode_Click`), `txtEmail` (`hotEmail_Click`), `txtPassword` (`hotPassword_Click`), `chkRemember` (`hotRemember_Click`), `btnCreate` (`hotCreate_Click`), `btnForgot` (`hotForgot_Click`), `btnLogin` (LOG IN HERE, `hotLogin_Click`), `btnGoogle` (`hotGoogle_Click`), `btnFacebook` (`hotFacebook_Click`), `hotCar` (bottom band: car and ledge, `hotCar_Click`), `btnHelp` (`hotHelp_Click`), `btnContact` (`hotContact_Click`) |
| `DashboardForm.cs` | the four cards (`btnStatRides` → `hotStatRides_Click`, `btnStatMoney` → `hotStatMoney_Click`, `btnStatCommission` → `hotStatCommission_Click`, `btnStatOnTrip` → `hotStatOnTrip_Click`), the rail items (`btnNavDashboard` → `hotNavDashboard_Click`, `btnNavUsers` → `hotNavUsers_Click`, `btnNavCars` → `hotNavCars_Click`, `btnNavTrips` → `hotNavTrips_Click`, `btnNavPayments` → `hotNavPayments_Click`, `btnNavReports` → `hotNavReports_Click`, `btnNavSettings` → `hotNavSettings_Click`), `btnLogout` → `hotLogout_Click`, `btnSession` (signed-in box) → `hotSession_Click`, `btnLoginsTitle`, `btnLoginsChip`, `gridLogins` (All logins table) and `panelLogins` → `hotLogins_Click` |
| `CustomerForm.cs` | `btnMap` and `txtFrom` / `txtTo` → `hotMap_Click`, `btnFare` (route + price) → `hotFare_Click`, `btnCall` (CALL RIDE) → `hotCall_Click`, `btnLogout` → `hotLogout_Click` |

### Open the forms in Design view (Visual Studio)

Every form has a `.Designer.cs` file and an `InitializeComponent()` method, so Visual Studio shows
the Design view:

1. In **Solution Explorer**, expand `Forms`. Each form (`LoginForm.cs`, `DashboardForm.cs`,
   `CustomerForm.cs`, `RegisterForm.cs`, `RideOfferForm.cs`, `ManageForm.cs`, `FieldForm.cs`,
   `DriversForm.cs`) has its `.Designer.cs` under it.
2. Right-click the form `.cs` file and click **View Designer** (or press **Shift+F7**).

The login page, the dashboard and the Call a Ride page are painted by custom controls (`UI/`)
in the running app. Their Designer files hold a control layout of the same page, so Design view
shows the page with clickable controls (see the table above):

- Login (`LoginForm.cs`): the light `panelCard` with the brand, the two text boxes, the
  Remember me tick box and the buttons, plus `btnHelp` and `btnContact` at the bottom.
- Dashboard (`DashboardForm.cs`): the left rail (`railPanel`) with the brand, the menu buttons,
  Log out and the signed-in box, and the main area (`mainPanel`) with the title, the four stat
  cards and the All logins table (`gridLogins`). The Designer shows the Super Admin page.
- Call a Ride (`CustomerForm.cs`): the title, Log out, the From and To text boxes, the map
  button (`btnMap`) with the area names, the route + fare card (`btnFare`) on top of it, the
  status line and the CALL RIDE button.

The other six forms have real WinForms controls in their `.Designer.cs` files (labels, text boxes,
the list and the buttons), so their Design view shows the same window as the app. A **single
click** selects a control. A **double-click** opens its click handler in the form's `.cs` file:

- `RegisterForm.cs`: `registerSave_Click` (Create) and `registerCancel_Click` (Cancel).
- `RideOfferForm.cs`: `rideAccept_Click` (Accept ride) and `rideReject_Click` (Reject).
- `FieldForm.cs`: `fieldOk_Click` (Save) and `fieldCancel_Click` (Cancel). The field rows are
  added in code, for the fields the caller asks for.
- `ManageForm.cs`: `addButton_Click`, `editButton_Click`, `deleteButton_Click`,
  `refreshButton_Click`, `closeButton_Click`, `searchBox_TextChanged`, `list_DoubleClick`,
  `list_SelectedIndexChanged`.
- `DriversForm.cs`: `bookButton_Click`, `refreshButton_Click`, `closeButton_Click`,
  `driverList_DoubleClick`, `driverList_SelectedIndexChanged`.

Before you open a form in Design view, press **Build > Rebuild Solution** once.

In Design view a **single click** selects a control (its name shows in the Properties window). A
**double-click** opens its handler in the form's `.cs` file (for example `hotLogin_Click`). In the
running app these design controls stay hidden and the form adds the painted page (`_screen`), so
the pages look and work the same as before. The Designer never touches SQL Server: forms that
need an account or a module use the demo values in `Forms/DesignSupport.cs` and skip the
database only while the Designer is open.

---

## 6. Put it on GitHub

Do this **once**, from one PC (yours), then your teammate clones it.

1. Install **Git** and **GitHub Desktop** (or use the Git inside Visual Studio).
2. In GitHub Desktop: **File → Add local repository** → choose this folder
   (the one containing `CarRentalManagement.sln`). It will say it's not a Git repo yet →
   click **create a repository** here.
3. Name it `CarRentalManagement`, keep the local path, then **Create repository**.
4. In the left panel you'll see all files. Write a first commit message
   (`Initial commit - CarRental project with SQL database`) and click **Commit to main**.
5. Click **Publish repository** at the top.
   - **Uncheck** "Keep this code private" if your faculty needs to see it.
   - Publish.
6. Copy the browser URL (e.g. `https://github.com/yourname/CarRentalManagement`) — that's the link
   you submit to faculty.

### 6.1 Your teammate joins

1. You: **Repository → Invite collaborator** is optional if the repo is public — a clone is enough.
2. Teammate: opens the repo page → green **Code** button → copy the HTTPS URL.
3. Teammate: GitHub Desktop → **File → Clone repository** → **URL** tab → paste → **Clone**.
4. Teammate follows **sections 3 and 4** above (`database.sql` in their own SSMS, then F5).

### 6.2 Daily work without breaking each other

- **Pull** before you start coding, **push** when you finish a feature.
- Work on separate files/screens (you: cars; teammate: trips) to avoid conflicts.
- `bin/`, `obj/` and `.vs/` are already in `.gitignore` — never commit them.

---

## 7. Common errors

| Message | Cause / fix |
|---|---|
| `A network-related or instance-specific error…` | Wrong `Data Source`, or SQL Server service stopped. The app already auto-tries the common local instance names, so start *SQL Server (SQLEXPRESS)* in `services.msc` first, then check the name in SSMS. |
| `Cannot open database "CarRentalDB"` | `database.sql` was never run on that server. The app now creates a missing database itself, so press **Create** (or restart the app) once more; if it still fails, run `database.sql` in SSMS. |
| `The certificate chain was issued by an authority that is not trusted` | Add `TrustServerCertificate=True;Encrypt=False;` to the connection string (already there by default). |
| `Login failed for user…` | Your Windows account has no access, or you switched to SQL auth without `User ID`/`Password`. |
| Yellow **not compatible** bar in VS | Project → Properties → Application → target **.NET 8.0** or newer. |
| NuGet restore failed | Solution → right-click → **Restore NuGet Packages**; needs internet the first time. |
| App opens but the login says "database not reachable" | Connection string still wrong — see 4.3. |

---

## 8. Scripts / commands (if you prefer the terminal)

```bash
dotnet restore                        # fetch NuGet packages
dotnet build                          # build
dotnet run --project CarRentalManagement
```
