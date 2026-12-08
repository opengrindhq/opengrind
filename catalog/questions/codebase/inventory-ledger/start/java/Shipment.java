import java.util.ArrayList;
import java.util.HashMap;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** A shipment: what it took from the shelf, so that returns can be checked against it. */
class Shipment {
    final int number;
    final String day;
    final Map<String, List<Piece>> pieces = new LinkedHashMap<>(); // item -> the pieces its lines took, in the order taken
    final Map<String, Integer> returned = new HashMap<>();         // item -> units of it returned so far

    Shipment(int number, String day) {
        this.number = number;
        this.day = day;
    }

    /** Adds what one line of the shipment took. */
    void add(String item, List<Piece> taken) {
        pieces.computeIfAbsent(item, k -> new ArrayList<>()).addAll(taken);
        returned.putIfAbsent(item, 0);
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

    long cost() {
        long total = 0;
        for (List<Piece> taken : pieces.values()) {
            for (Piece piece : taken) total += piece.cost();
        }
        return total;
    }
}
