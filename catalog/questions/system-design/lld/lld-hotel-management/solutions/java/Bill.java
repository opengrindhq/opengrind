import java.util.ArrayList;
import java.util.List;

/** What a guest owes, made once at check-out. */
class Bill {
    final int nights;
    final int rate;
    final List<Charge> charges;

    Bill(int nights, int rate, List<Charge> charges) {
        this.nights = nights;
        this.rate = rate;
        this.charges = charges;
    }

    long total() {
        long total = (long) nights * rate;
        for (Charge charge : charges) {
            total += charge.cents;
        }
        return total;
    }

    List<String> lines() {
        List<String> lines = new ArrayList<>();
        lines.add("room " + nights + " x " + rate);
        for (Charge charge : charges) {
            lines.add(charge.item + " " + charge.cents);
        }
        return lines;
    }
}
