/** One numbered slot: its price and how many items are left. */
class Slot {
    final int number;
    int price = 0;
    int count = 0;

    Slot(int number) {
        this.number = number;
    }

    void restock(int price, int count) {
        this.price = price;
        this.count += count;
    }

    boolean isEmpty() {
        return count == 0;
    }

    void takeOne() {
        count--;
    }
}
