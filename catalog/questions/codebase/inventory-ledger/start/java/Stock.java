import java.util.ArrayList;
import java.util.List;

/** Units that joined the shelf together at one unit cost: a receipt, a return, or extra units a count found. */
class Lot {
    final String day;
    final int quantity;
    int left;
    final long unitMills;
    final String source; // "receipt", "return" or "count"

    Lot(String day, int quantity, long unitMills, String source) {
        this.day = day;
        this.quantity = quantity;
        this.left = quantity;
        this.unitMills = unitMills;
        this.source = source;
    }

    @Override
    public String toString() {
        return "Lot(" + day + ", " + left + "/" + quantity + " at " + unitMills + " mills, " + source + ")";
    }
}

/** Units that one line of a move took from one lot. */
class Piece {
    final Lot lot;
    final int units;

    Piece(Lot lot, int units) {
        this.lot = lot;
        this.units = units;
    }

    long cost() {
        return Money.pieceCost(units, lot.unitMills);
    }
}

/** The stock of one item: its lots in the order they joined the shelf, and taking from the oldest. */
class Stock {
    final String item;
    final List<Lot> lots = new ArrayList<>(); // oldest first; a used-up lot stays, so the stock report can show where units went
    int onHand;
    long receiptMills; // the unit cost of the latest receipt, for counts that find extra units

    Stock(String item) {
        this.item = item;
    }

    void receive(String day, int quantity, long unitMills) {
        add(new Lot(day, quantity, unitMills, "receipt"));
        receiptMills = unitMills;
    }

    void add(Lot lot) {
        lots.add(lot);
        onHand += lot.left;
    }

    /** Takes units from the oldest lots first and returns the pieces taken. The caller checks there are enough. */
    List<Piece> take(int quantity) {
        List<Piece> pieces = new ArrayList<>();
        int wanted = quantity;
        for (Lot lot : lots) {
            if (wanted == 0) break;
            if (lot.left == 0) continue;
            int units = Math.min(wanted, lot.left);
            lot.left -= units;
            wanted -= units;
            pieces.add(new Piece(lot, units));
        }
        onHand -= quantity;
        return pieces;
    }

    /** What the units on the shelf are worth, in cents. */
    long value() {
        long total = 0;
        for (Lot lot : lots) total += lot.left * Money.cents(lot.unitMills);
        return total;
    }
}
