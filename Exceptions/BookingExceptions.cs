namespace MovieSeatBookingMVC.Exceptions;

public sealed class SeatAlreadyBookedException(string message) : Exception(message);
public sealed class BookingSessionExpiredException(string message) : Exception(message);
