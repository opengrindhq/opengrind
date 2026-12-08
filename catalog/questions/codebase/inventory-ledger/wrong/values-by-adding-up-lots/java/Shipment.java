import java.util.ArrayList;
import java.util.HashMap;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** A shipment: what it took from the shelf, so that returns can be checked against it. */
class Shipment {
    /** What one line took, and where the item's first lot with units left was before it, for undo. */
    static class Line {
        final String item;
        final List<Piece> pieces;
        final int firstBefore;

        Line(String item, List<Piece> pieces, int firstBefore) {
            this.item = item;
            this.pieces = pieces;
            this.firstBefore = firstBefore;
        }
    }

    final int number;
    final String day;
    final Map<String, List<Piece>> pieces = new LinkedHashMap<>(); // item -> the pieces its lines took, in the order taken
    final Map<String, Integer> returned = new HashMap<>();         // item -> units of it returned so far
    final List<Line> lines = new ArrayList<>();

    Shipment(int number, String day) {
        this.number = number;
        this.day = day;
    }

    /** Adds what one line of the shipment took; firstBefore is where the item's first lot with units left was before. */
    void add(String item, List<Piece> taken, int firstBefore) {
        pieces.computeIfAbsent(item, k -> new ArrayList<>()).addAll(taken);
        returned.putIfAbsent(item, 0);
        lines.add(new Line(item, taken, firstBefore));
    }

    int shipped(String item) {
        int units = 0;
        for (Piece piece : pieces.getOrDefault(item, List.of())) units += piece.units;
        return units;
    }

    /** Whether quantity units of item can still come back from this shipment. */
    boolean canReturn(String item, int quantity) {
        if (!pieces.containsKey(item) || quantity < 1) return false;
        return quantity <= shipped(item) - returned.get(item);
    }

    /** What a return of quantity units brings back, one piece per lot: the units taken last come back first. */
    List<Piece> comingBack(String item, int quantity) {
        int skip = returned.get(item);
        List<Piece> taken = pieces.get(item), out = new ArrayList<>();
        for (int i = taken.size() - 1; i >= 0 && quantity > 0; i--) {
            Piece piece = taken.get(i);
            if (skip >= piece.units) {
                skip -= piece.units;
                continue;
            }
            int units = Math.min(piece.units - skip, quantity);
            skip = 0;
            Piece last = out.isEmpty() ? null : out.get(out.size() - 1);
            if (last != null && last.lot == piece.lot) out.set(out.size() - 1, new Piece(piece.lot, last.units + units));
            else out.add(new Piece(piece.lot, units));
            quantity -= units;
        }
        return out;
    }

    long cost() {
        long total = 0;
        for (List<Piece> taken : pieces.values()) {
            for (Piece piece : taken) total += piece.cost();
        }
        return total;
    }
}
