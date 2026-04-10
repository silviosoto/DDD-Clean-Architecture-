// =============================================================================
// VALUE OBJECT: Address (Dirección)
// =============================================================================
// La dirección de entrega es otro Value Object clásico. Una dirección no
// "cambia" con el tiempo: si el cliente cambia de dirección, se crea una
// nueva dirección; no se modifica la existente.
// =============================================================================

using DDD.OrderManagement.Domain.Common;

namespace DDD.OrderManagement.Domain.ValueObjects;

/// <summary>
/// Dirección de entrega. Inmutable por diseño.
/// </summary>
public class Address : ValueObject
{
    public string Street { get; }
    public string City { get; }
    public string Country { get; }
    public string ZipCode { get; }

    private Address(string street, string city, string country, string zipCode)
    {
        Street = street;
        City = city;
        Country = country;
        ZipCode = zipCode;
    }

    /// <summary>
    /// Factory Method con validaciones de negocio para la dirección.
    /// </summary>
    public static Address Create(string street, string city, string country, string zipCode)
    {
        if (string.IsNullOrWhiteSpace(street))
            throw new ArgumentException("La calle no puede estar vacía.");

        if (string.IsNullOrWhiteSpace(city))
            throw new ArgumentException("La ciudad no puede estar vacía.");

        if (string.IsNullOrWhiteSpace(country))
            throw new ArgumentException("El país no puede estar vacío.");

        // Nota: No validamos que el ZipCode exista realmente (eso sería
        // infraestructura, no dominio). Solo validamos el formato básico.
        if (string.IsNullOrWhiteSpace(zipCode))
            throw new ArgumentException("El código postal no puede estar vacío.");

        return new Address(street, city, country, zipCode);
    }

    protected override IEnumerable<object> GetAtomicValues()
    {
        yield return Street;
        yield return City;
        yield return Country;
        yield return ZipCode;
    }

    public override string ToString() => $"{Street}, {City}, {Country} {ZipCode}";
}
