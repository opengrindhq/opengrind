/** One delivery partner, and the order they carry, if any. */
class Rider {
    final String name;
    Order order = null;

    Rider(String name) {
        this.name = name;
    }
}
