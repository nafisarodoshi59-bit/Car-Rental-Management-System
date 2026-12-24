using CarRentalManagement.Data;

namespace CarRentalManagement.Forms;

/// <summary>
/// The four things a person can manage: logins, cars, trips and payments. Each class
/// only translates between the <see cref="ManageForm"/> list and the Data layer, so the
/// SQL stays in one place and the window stays generic.
/// </summary>
internal static class ModuleText
{
    public static string Role(UserRole role) => role switch
    {
        UserRole.SuperAdmin => "Super Admin",
        UserRole.Admin => "Admin",
        _ => "Customer"
    };

    public static UserRole ParseRole(string text) => text switch
    {
        "Super Admin" => UserRole.SuperAdmin,
        "Admin" => UserRole.Admin,
        _ => UserRole.Customer
    };

    public static string Required(string? value, string what)
    {
        string text = (value ?? string.Empty).Trim();
        if (text.Length == 0) throw new InvalidOperationException($"{what} cannot be empty.");
        return text;
    }

    public static int Number(string? value, string what, int min, int max)
    {
        if (!int.TryParse((value ?? string.Empty).Trim(), out int number))
            throw new InvalidOperationException($"{what} must be a whole number.");
        if (number < min || number > max)
            throw new InvalidOperationException($"{what} must be between {min} and {max}.");
        return number;
    }

    public static decimal Amount(string? value, string what)
    {
        if (!decimal.TryParse((value ?? string.Empty).Trim(), out decimal number))
            throw new InvalidOperationException($"{what} must be a number, for example 3200.");
        if (number <= 0) throw new InvalidOperationException($"{what} must be more than zero.");
        return number;
    }

    public static DateTime Day(string? value, string what)
    {
        string text = (value ?? string.Empty).Trim();
        if (!DateTime.TryParse(text, out DateTime day))
            throw new InvalidOperationException($"{what} must be a date, for example {DateTime.Today:yyyy-MM-dd}.");
        return day.Date;
    }

    public static string Date(DateTime day) => day.ToString("yyyy-MM-dd");
}

// --------------------------------------------------------------------- users

internal sealed class UsersModule : IModule
{
    private static readonly string[] Roles = { "Super Admin", "Admin", "Customer" };
    private static readonly string[] Customers = { "Customer" };

    private readonly Account _actor;
    private readonly bool _customersOnly;

    public UsersModule(Account actor, bool customersOnly = false)
    {
        _actor = actor;
        _customersOnly = customersOnly;
    }

    public string Title => _customersOnly ? "Customers" : "Users & Logins";

    public string Subtitle => _customersOnly
        ? "The customers who booked with you. Add, edit, block or delete a login."
        : "Every login in the system. Add a person, change their role, block or delete them.";

    public string[] Columns => new[] { "Name", "Email", "Mobile", "Role", "Status" };

    public bool CanAdd => true;
    public bool CanEdit => true;
    public bool CanDelete => true;
    public bool HasSearch => true;

    public List<ManageItem> Load(string search)
    {
        string q = (search ?? string.Empty).Trim();

        return Users.All()
            .Where(a => !_customersOnly || a.Role == UserRole.Customer)
            .Where(a => q.Length == 0 ||
                        a.Name.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        a.Email.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        a.Mobile.Contains(q, StringComparison.OrdinalIgnoreCase))
            .Select(a => new ManageItem(a.Id, new[]
            {
                a.Name, a.Email, a.Mobile, ModuleText.Role(a.Role), a.Active ? "Active" : "Blocked"
            }))
            .ToList();
    }

    public bool Add(IWin32Window owner)
    {
        var values = FieldForm.Ask(owner, "Add a login", "Name, email and a starting password.",
            new FieldForm.Field("Full name"),
            new FieldForm.Field("Email", Options: null),
            new FieldForm.Field("Mobile", "01700-000000"),
            new FieldForm.Field("Role", "Customer", Options: _customersOnly ? Customers : Roles),
            new FieldForm.Field("Password", Options: null, Password: true));

        if (values is null) return false;

        string name = ModuleText.Required(values[0], "Full name");
        string email = ModuleText.Required(values[1], "Email");
        string mobile = ModuleText.Required(values[2], "Mobile");
        string password = ModuleText.Required(values[4], "Password");

        if (!email.Contains('@') || !email.Contains('.'))
            throw new InvalidOperationException("Email must look like name@gmail.com.");
        if (password.Length < 5)
            throw new InvalidOperationException("Password must be at least 5 characters.");

        Users.Add(name, email, mobile, ModuleText.ParseRole(values[3]), password);
        return true;
    }

    public bool Edit(IWin32Window owner, int id)
    {
        var account = Users.All().FirstOrDefault(a => a.Id == id);
        if (account is null) return false;

        var values = FieldForm.Ask(owner, "Edit login", "Change anything, or leave the password blank to keep it.",
            new FieldForm.Field("Full name", account.Name),
            new FieldForm.Field("Email", account.Email),
            new FieldForm.Field("Mobile", account.Mobile),
            new FieldForm.Field("Role", ModuleText.Role(account.Role), Options: _customersOnly ? Customers : Roles),
            new FieldForm.Field("Status", account.Active ? "Active" : "Blocked",
                Options: new[] { "Active", "Blocked" }),
            new FieldForm.Field("New password (blank = unchanged)", Options: null, Password: true));

        if (values is null) return false;

        string name = ModuleText.Required(values[0], "Full name");
        string email = ModuleText.Required(values[1], "Email");
        string mobile = ModuleText.Required(values[2], "Mobile");
        var role = ModuleText.ParseRole(values[3]);
        bool active = values[4] == "Active";
        string password = values[5];

        if (!email.Contains('@') || !email.Contains('.'))
            throw new InvalidOperationException("Email must look like name@gmail.com.");

        if (account.Id == _actor.Id && (role != _actor.Role || !active))
            throw new InvalidOperationException("You cannot change your own role or block yourself.");

        Users.Update(account.Id, name, email, mobile, role);
        Users.SetActive(account.Id, active);
        if (password.Length > 0) Users.ResetPassword(account.Id, password);

        return true;
    }

    public bool Delete(IWin32Window owner, int id)
    {
        if (id == _actor.Id)
            throw new InvalidOperationException("You cannot delete the login you are using right now.");

        Users.Delete(id);
        return true;
    }
}

// ---------------------------------------------------------------------- cars

internal sealed class CarsModule : IModule
{
    private readonly Account _actor;

    public CarsModule(Account actor) => _actor = actor;

    public string Title => "Cars";
    public string Subtitle => "The fleet. Add a car, change its rate or status, remove one that is sold.";
    public string[] Columns => new[] { "Plate", "Car", "Year", "Category", "Seats", "Rate", "Status" };

    public bool CanAdd => true;
    public bool CanEdit => true;
    public bool CanDelete => true;
    public bool HasSearch => true;

    public List<ManageItem> Load(string search)
    {
        string q = (search ?? string.Empty).Trim();

        return Cars.All()
            .Where(c => q.Length == 0 ||
                        c.PlateNo.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        c.Make.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        c.Model.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        c.Status.Contains(q, StringComparison.OrdinalIgnoreCase))
            .Select(c => new ManageItem(c.Id, new[]
            {
                c.PlateNo, c.Name, c.Year.ToString(), c.Category, c.Seats.ToString(),
                Money.Format(c.DailyRate), c.Status
            }))
            .ToList();
    }

    public bool Add(IWin32Window owner)
    {
        var values = FieldForm.Ask(owner, "Add a car", "Everything the fleet list needs to know.",
            new FieldForm.Field("Plate number", "DHA-GA-11-0000"),
            new FieldForm.Field("Make", "Toyota"),
            new FieldForm.Field("Model", "Corolla Axio"),
            new FieldForm.Field("Year", DateTime.Today.Year.ToString()),
            new FieldForm.Field("Category", CarCategory.Sedan, Options: CarCategory.All),
            new FieldForm.Field("Seats", "4"),
            new FieldForm.Field("Daily rate (taka)", "3000"),
            new FieldForm.Field("Status", CarStatus.Available, Options: CarStatus.All));

        if (values is null) return false;

        var car = new Car
        {
            PlateNo = ModuleText.Required(values[0], "Plate number"),
            Make = ModuleText.Required(values[1], "Make"),
            Model = ModuleText.Required(values[2], "Model"),
            Year = ModuleText.Number(values[3], "Year", 1990, 2100),
            Category = values[4],
            Seats = ModuleText.Number(values[5], "Seats", 2, 20),
            DailyRate = ModuleText.Amount(values[6], "Daily rate"),
            Status = values[7],
            OwnerId = _actor.Id
        };

        Cars.Add(car);
        return true;
    }

    public bool Edit(IWin32Window owner, int id)
    {
        var car = Cars.Get(id);
        if (car is null) return false;

        var values = FieldForm.Ask(owner, "Edit car", "Change the plate, the rate, the status — anything.",
            new FieldForm.Field("Plate number", car.PlateNo),
            new FieldForm.Field("Make", car.Make),
            new FieldForm.Field("Model", car.Model),
            new FieldForm.Field("Year", car.Year.ToString()),
            new FieldForm.Field("Category", car.Category, Options: CarCategory.All),
            new FieldForm.Field("Seats", car.Seats.ToString()),
            new FieldForm.Field("Daily rate (taka)", car.DailyRate.ToString("0.##")),
            new FieldForm.Field("Status", car.Status, Options: CarStatus.All));

        if (values is null) return false;

        car.PlateNo = ModuleText.Required(values[0], "Plate number");
        car.Make = ModuleText.Required(values[1], "Make");
        car.Model = ModuleText.Required(values[2], "Model");
        car.Year = ModuleText.Number(values[3], "Year", 1990, 2100);
        car.Category = values[4];
        car.Seats = ModuleText.Number(values[5], "Seats", 2, 20);
        car.DailyRate = ModuleText.Amount(values[6], "Daily rate");
        car.Status = values[7];

        Cars.Update(car);
        return true;
    }

    public bool Delete(IWin32Window owner, int id)
    {
        Cars.Delete(id);
        return true;
    }
}

// --------------------------------------------------------------------- trips

internal sealed class TripsModule : IModule
{
    private readonly Account _actor;
    private readonly bool _mine;
    private readonly int? _driverId;

    public TripsModule(Account actor, bool mine = false, int? driverId = null)
    {
        _actor = actor;
        _mine = mine || actor.Role == UserRole.Customer;
        _driverId = driverId;
    }

    public string Title => _driverId is not null ? "My Rides" : _mine ? "My Trips" : "Trips";
    public string Subtitle => _driverId is not null
        ? "Every ride you drove, what you earned (75%) and the app's 25%."
        : _mine
        ? "Every trip booked on your account. Book a new one, or cancel a trip you no longer need."
        : "Every booking. Move a trip forward, assign a driver, or remove a cancelled one.";
    public string[] Columns => new[] { "Customer", "Car", "Driver", "Pickup", "Drop", "Dates", "Amount", "Status" };

    public bool CanAdd => _driverId is null;
    public bool CanEdit => true;
    public bool CanDelete => !_mine && _driverId is null;
    public bool HasSearch => true;

    public List<ManageItem> Load(string search)
    {
        string q = (search ?? string.Empty).Trim();

        var source = _driverId is not null
            ? Trips.ForDriver(_driverId.Value)
            : Trips.All(customerId: _mine ? _actor.Id : null);

        return source
            .Where(t => q.Length == 0 ||
                        t.CustomerName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        t.CarName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        t.Status.Contains(q, StringComparison.OrdinalIgnoreCase))
            .Select(t => new ManageItem(t.Id, new[]
            {
                t.CustomerName, t.CarName, t.DriverName, t.PickupLocation, t.DropLocation,
                t.DateText, Money.Format(t.TotalAmount), t.Status
            }))
            .ToList();
    }

    public bool Add(IWin32Window owner)
    {
        var plates = Cars.All().Select(c => c.PlateNo).ToArray();
        if (plates.Length == 0)
            throw new InvalidOperationException("There are no cars in the fleet yet. Add a car first.");

        return BookCore(owner, null);
    }

    /// <summary>Books a ride for the signed-in customer with the chosen driver already picked.</summary>
    public static bool Book(IWin32Window owner, Account actor, bool selfOnly, int? presetDriver)
    {
        var module = new TripsModule(actor, mine: selfOnly);
        return module.BookCore(owner, presetDriver);
    }

    /// <summary>
    /// The one booking form, shared by "Book a Car" and "Find a Driver".
    /// A customer picks a driver who is free: the trip starts as Assigned and that
    /// driver owns it. "Any available driver" leaves it Requested. An Admin or
    /// Super Admin booking for a customer is the driver himself.
    /// </summary>
    private bool BookCore(IWin32Window owner, int? presetDriver)
    {
        var plates = Cars.All().Select(c => c.PlateNo).ToArray();
        if (plates.Length == 0)
            throw new InvalidOperationException("There are no cars in the fleet yet. Add a car first.");

        // drivers who are free right now; the chosen one is moved to the front
        var free = _mine
            ? Reports.Drivers().Where(d => d.Status == "Available").Select(d => d.Driver).ToList()
            : new List<Account>();

        if (presetDriver is not null && free.All(d => d.Id != presetDriver))
        {
            var picked = Users.All().FirstOrDefault(u => u.Id == presetDriver);
            if (picked is not null) free.Insert(0, picked);
        }

        var fields = new List<FieldForm.Field>();

        if (!_mine)
            fields.Add(new FieldForm.Field("Customer email"));

        int plateAt = fields.Count;
        fields.Add(new FieldForm.Field("Car plate", plates[0], Options: plates));

        int driverAt = -1;
        if (_mine && free.Count > 0)
        {
            var names = new[] { "Any available driver" }.Concat(free.Select(d => d.Name)).ToArray();
            string first = presetDriver is null ? names[0] : free.First(d => d.Id == presetDriver).Name;
            driverAt = fields.Count;
            fields.Add(new FieldForm.Field("Driver", first, Options: names));
        }

        int nameAt = fields.Count;
        fields.Add(new FieldForm.Field("Driver name (blank = self drive)", string.Empty));
        int pickAt = fields.Count;
        fields.Add(new FieldForm.Field("Pickup location", "Dhanmondi"));
        int dropAt = fields.Count;
        fields.Add(new FieldForm.Field("Drop location", "Uttara"));
        int startAt = fields.Count;
        fields.Add(new FieldForm.Field("Start date", ModuleText.Date(DateTime.Today)));
        int endAt = fields.Count;
        fields.Add(new FieldForm.Field("End date", ModuleText.Date(DateTime.Today.AddDays(1))));

        var values = FieldForm.Ask(owner, "Book a car",
            _mine
                ? "Pick a car, the days you need it, and a driver who is free."
                : "Pick a car and the days the customer needs it.",
            fields.ToArray());

        if (values is null) return false;

        int customerId = _mine
            ? _actor.Id
            : Users.All().FirstOrDefault(a =>
                string.Equals(a.Email, ModuleText.Required(values[0], "Customer email"), StringComparison.OrdinalIgnoreCase))?.Id
              ?? throw new InvalidOperationException("No login with that email. Add the customer first.");

        string plate = ModuleText.Required(values[plateAt], "Car plate");
        var car = Cars.All().FirstOrDefault(c =>
            string.Equals(c.PlateNo, plate, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException($"No car with plate {plate}.");

        DateTime startDay = ModuleText.Day(values[startAt], "Start date");
        DateTime endDay = ModuleText.Day(values[endAt], "End date");
        if (endDay < startDay) throw new InvalidOperationException("End date cannot be before the start date.");

        int? driverId = null;
        string status = TripStatus.Requested;

        if (driverAt >= 0 && values[driverAt] != "Any available driver")
        {
            var chosen = free.FirstOrDefault(d => d.Name == values[driverAt])
                ?? throw new InvalidOperationException("That driver just took another trip. Pick again.");

            driverId = chosen.Id;
            status = TripStatus.Assigned;
        }
        else if (!_mine)
        {
            driverId = _actor.Id;
        }

        var trip = new Trip
        {
            CustomerId = customerId,
            CarId = car.Id,
            DriverName = values[nameAt].Trim(),
            PickupLocation = ModuleText.Required(values[pickAt], "Pickup location"),
            DropLocation = ModuleText.Required(values[dropAt], "Drop location"),
            StartDate = startDay,
            EndDate = endDay,
            TotalAmount = Trips.Quote(car.Id, startDay, endDay),
            Status = status,
            ApprovedById = driverId
        };

        int id = Trips.Add(trip);
        trip.Id = id;

        // the fare is paid when the car is booked, so Super Admin sees the ride and the
        // money at once; the 75 / 25 split is worked out from this amount
        Payments.Add(new Payment
        {
            TripId = id,
            Amount = trip.TotalAmount,
            Method = PayMethod.Cash,
            Status = PayStatus.Paid,
            PaidOn = DateTime.Now,
            Reference = $"BOOK-{id}"
        });

        // a driver who is already accepted puts the car on trip; 25% of the fare is the app's
        if (status == TripStatus.Assigned) Trips.SetStatus(id, status, driverId);

        return true;
    }

    public bool Edit(IWin32Window owner, int id)
    {
        var trip = Trips.Get(id);
        if (trip is null) return false;

        if (_mine)
        {
            var options = new[] { trip.Status, TripStatus.Cancelled };
            var cancel = FieldForm.Ask(owner, "Change this trip",
                "You can cancel a trip that has not finished yet.",
                new FieldForm.Field("Status", trip.Status, Options: options));

            if (cancel is null) return false;
            if (cancel[0] == TripStatus.Cancelled && trip.Status != TripStatus.Cancelled)
                Trips.SetStatus(id, TripStatus.Cancelled);

            return true;
        }

        var values = FieldForm.Ask(owner, "Edit trip", "Assign a driver, move the dates or change the status.",
            new FieldForm.Field("Driver name", trip.DriverName),
            new FieldForm.Field("Pickup location", trip.PickupLocation),
            new FieldForm.Field("Drop location", trip.DropLocation),
            new FieldForm.Field("Start date", ModuleText.Date(trip.StartDate)),
            new FieldForm.Field("End date", ModuleText.Date(trip.EndDate)),
            new FieldForm.Field("Status", trip.Status, Options: TripStatus.All));

        if (values is null) return false;

        trip.DriverName = values[0].Trim();
        trip.PickupLocation = ModuleText.Required(values[1], "Pickup location");
        trip.DropLocation = ModuleText.Required(values[2], "Drop location");
        trip.StartDate = ModuleText.Day(values[3], "Start date");
        trip.EndDate = ModuleText.Day(values[4], "End date");
        string status = values[5];

        if (trip.EndDate < trip.StartDate)
            throw new InvalidOperationException("End date cannot be before the start date.");

        trip.TotalAmount = Trips.Quote(trip.CarId, trip.StartDate, trip.EndDate);
        Trips.Update(trip);

        // the paid amount follows the new dates, so the money cards stay true
        var paid = Payments.All().FirstOrDefault(p => p.TripId == id);
        if (paid is not null && paid.Amount != trip.TotalAmount)
        {
            paid.Amount = trip.TotalAmount;
            Payments.Update(paid);
        }

        Trips.SetStatus(id, status, _actor.Id);

        return true;
    }

    public bool Delete(IWin32Window owner, int id)
    {
        // the money row points at the trip, so remove it first or SQL Server refuses
        foreach (var payment in Payments.All().Where(p => p.TripId == id).ToList())
            Payments.Delete(payment.Id);

        Trips.Delete(id);
        return true;
    }
}

// ------------------------------------------------------------------ payments

internal sealed class PaymentsModule : IModule
{
    private readonly Account _actor;
    private readonly bool _mine;

    public PaymentsModule(Account actor, bool mine = false)
    {
        _actor = actor;
        _mine = mine || actor.Role == UserRole.Customer;
    }

    public string Title => "Payments";
    public string Subtitle => _mine
        ? "What you paid and what is still due. Pay a pending bill here."
        : "Every payment. Record a new one, mark a bill paid, or delete a wrong entry.";
    public string[] Columns => new[] { "Customer", "Car", "Amount", "Method", "Status", "Paid on", "Reference" };

    public bool CanAdd => !_mine;
    public bool CanEdit => true;
    public bool CanDelete => !_mine;
    public bool HasSearch => true;

    public List<ManageItem> Load(string search)
    {
        string q = (search ?? string.Empty).Trim();

        return Payments.All(customerId: _mine ? _actor.Id : null)
            .Where(p => q.Length == 0 ||
                        p.CustomerName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        p.Status.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        p.Method.Contains(q, StringComparison.OrdinalIgnoreCase))
            .Select(p => new ManageItem(p.Id, new[]
            {
                p.CustomerName, p.CarName, Money.Format(p.Amount), p.Method, p.Status,
                p.PaidText, p.Reference
            }))
            .ToList();
    }

    public bool Add(IWin32Window owner)
    {
        var values = FieldForm.Ask(owner, "Record a payment", "A payment always belongs to one trip.",
            new FieldForm.Field("Trip id", "1"),
            new FieldForm.Field("Amount (taka)", "3200"),
            new FieldForm.Field("Method", PayMethod.Cash, Options: PayMethod.All),
            new FieldForm.Field("Status", PayStatus.Pending, Options: PayStatus.All),
            new FieldForm.Field("Reference (bKash / Nagad id)", string.Empty));

        if (values is null) return false;

        var payment = new Payment
        {
            TripId = ModuleText.Number(values[0], "Trip id", 1, int.MaxValue),
            Amount = ModuleText.Amount(values[1], "Amount"),
            Method = values[2],
            Status = values[3],
            Reference = values[4].Trim(),
            PaidOn = values[3] == PayStatus.Paid ? DateTime.Now : null
        };

        Payments.Add(payment);
        return true;
    }

    public bool Edit(IWin32Window owner, int id)
    {
        var payment = Payments.All().FirstOrDefault(p => p.Id == id);
        if (payment is null) return false;

        var values = FieldForm.Ask(owner, _mine ? "Pay this bill" : "Edit payment",
            _mine ? "Choose Paid to record this bill as settled today." : "Change the amount, method or status.",
            new FieldForm.Field("Amount (taka)", payment.Amount.ToString("0.##")),
            new FieldForm.Field("Method", payment.Method, Options: PayMethod.All),
            new FieldForm.Field("Status", payment.Status, Options: PayStatus.All),
            new FieldForm.Field("Reference", payment.Reference));

        if (values is null) return false;

        payment.Amount = ModuleText.Amount(values[0], "Amount");
        payment.Method = values[1];
        payment.Status = values[2];
        payment.Reference = values[3].Trim();
        if (payment.Status == PayStatus.Paid && payment.PaidOn is null) payment.PaidOn = DateTime.Now;
        if (payment.Status != PayStatus.Paid) payment.PaidOn = null;

        Payments.Update(payment);
        return true;
    }

    public bool Delete(IWin32Window owner, int id)
    {
        Payments.Delete(id);
        return true;
    }
}
