/** One extra on a bill. */
class Charge {
    final String item;
    final long cents;

    Charge(String item, long cents) {
        this.item = item;
        this.cents = cents;
    }
}
