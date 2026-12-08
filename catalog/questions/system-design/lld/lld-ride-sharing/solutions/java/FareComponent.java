/** One part of a fare, worked out from a finished trip. */
interface FareComponent {
    long cents(Trip trip);
}
