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
    int first;          // every lot before this one is used up, and every lot from it on has units left
    int onHand;
    long worth;         // what the units on the shelf are worth, in cents, kept up to date by every change
    long receiptMills;  // the unit cost of the latest receipt, for counts that find extra units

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
        worth += Money.pieceCost(lot.left, lot.unitMills);
    }

    /** Takes the newest lot off the shelf, when the move that added it is undone. Nothing has been taken from it. */
    void dropLast() {
        Lot lot = lots.remove(lots.size() - 1);
        onHand -= lot.left;
        worth -= Money.pieceCost(lot.left, lot.unitMills);
    }

    /** Takes units from the oldest lots first and returns the pieces taken. The caller checks there are enough. */
    List<Piece> take(int quantity) {
        List<Piece> pieces = new ArrayList<>();
        while (quantity > 0) {
            Lot lot = lots.get(first);
            int units = Math.min(quantity, lot.left);
            setLeft(lot, lot.left - units);
            quantity -= units;
            pieces.add(new Piece(lot, units));
            if (lot.left == 0) first++;
        }
        return pieces;
    }

    /** Puts taken pieces back in the lots they came from, undoing a take that started with first at the given place. */
    void putBack(List<Piece> pieces, int firstBefore) {
        for (int i = pieces.size() - 1; i >= 0; i--) {
            Piece piece = pieces.get(i);
            setLeft(piece.lot, piece.lot.left + piece.units);
        }
        first = firstBefore;
    }

    /** What the units on the shelf are worth, in cents. */
    long value() {
        long mills = 0;
        for (int i = first; i < lots.size(); i++) mills += lots.get(i).left * lots.get(i).unitMills;
        return Money.cents(mills);
    }

    private void setLeft(Lot lot, int left) {
        onHand += left - lot.left;
        worth += Money.pieceCost(left, lot.unitMills) - Money.pieceCost(lot.left, lot.unitMills);
        lot.left = left;
    }
}
