import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * Orders, and the zone each one was delivered from.
 *
 * <p>An order belongs to the zone that covered its address when it was placed. Zones added later
 * don't take orders from the past: the kitchen that cooked them has already been paid.
 */
final class OrderBook {
    private final Map<String, String> zoneOf = new HashMap<>(); // order id -> zone id, or "" when no zone covered it
    private final Map<String, Integer> counts = new HashMap<>(); // zone id -> how many orders it has had
    private int turnedAway = 0;

    void record(String order, String zoneId) {
        if (zoneOf.containsKey(order)) {
            throw new IllegalArgumentException("order " + order + " was already placed");
        }
        zoneOf.put(order, zoneId);
        if (!zoneId.isEmpty()) {
            counts.merge(zoneId, 1, Integer::sum);
        } else {
            turnedAway++;
        }
    }

    int count(String zoneId) {
        return counts.getOrDefault(zoneId, 0);
    }

    /** The k zones with the most orders, most first, ties by id. */
    List<String> busiest(int k) {
        List<Map.Entry<String, Integer>> ranked = new ArrayList<>(counts.entrySet());
        ranked.sort((a, b) -> !a.getValue().equals(b.getValue())
                ? Integer.compare(b.getValue(), a.getValue())
                : a.getKey().compareTo(b.getKey()));
        List<String> out = new ArrayList<>();
        for (int i = 0; i < Math.min(k, ranked.size()); i++) {
            out.add(ranked.get(i).getKey());
        }
        return out;
    }

    int turnedAway() {
        return turnedAway;
    }

    int size() {
        return zoneOf.size();
    }
}
