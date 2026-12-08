import java.util.ArrayList;
import java.util.List;

/** The numbered slots, and the one place an item leaves the machine. */
class Shelf {
    private final List<Slot> slots = new ArrayList<>();

    Shelf(int count) {
        for (int number = 1; number <= count; number++) {
            slots.add(new Slot(number));
        }
    }

    Slot find(int number) {
        return number >= 1 && number <= slots.size() ? slots.get(number - 1) : null;
    }

    boolean restock(int number, int price, int count) {
        Slot slot = find(number);
        if (slot == null || price <= 0 || price % 5 != 0 || count <= 0) {
            return false;
        }
        slot.restock(price, count);
        return true;
    }

    int stock(int number) {
        Slot slot = find(number);
        return slot == null ? 0 : slot.count;
    }

    /** Every check first, then the item and the money. Null when the sale is refused. */
    Integer sell(int number, Payment payment) {
        Slot slot = find(number);
        if (slot == null || slot.isEmpty() || !payment.canPay(slot.price)) {
            return null;
        }
        slot.takeOne();
        return payment.pay(slot.price);
    }
}
