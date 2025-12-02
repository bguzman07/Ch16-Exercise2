namespace CustomerMaintenance;

/// <summary>
/// Creates a customer object with variables and a method.
/// </summary>
public class Customer
{
    /// <summary>
    /// Sets a customer object without parameters.
    /// </summary>
    public Customer() { }

    /// <summary>
    /// Sets a customer object with parameters.
    /// </summary>
    /// <param name="firstName"> The first name of the customer. </param>
    /// <param name="lastName"> The last name of the customer. </param>
    /// <param name="email"> The email of the customer. </param>
    public Customer(string firstName, string lastName, string email) =>
        (this.FirstName, this.LastName, this.Email) = (firstName, lastName, email);

    /// <summary>
    /// The text for the first name of the customer.
    /// </summary>
    public string FirstName { get; set; } = "";

    /// <summary>
    /// The text for the first name of the customer.
    /// </summary>
    public string LastName { get; set; } = "";

    /// <summary>
    /// The text for the email of the customer.
    /// </summary>
    public string Email { get; set; } = "";

    /// <summary>
    /// Formats a string for the display text.
    /// </summary>
    /// <returns>A string including the first name, last name, and email of the customer.</returns>
    public string GetDisplayText() => $"{FirstName} {LastName}, {Email}";
}