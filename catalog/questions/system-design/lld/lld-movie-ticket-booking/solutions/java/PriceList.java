import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** The price of each kind of seat in one show, in cents. */
class PriceList {
    private final Map<String, Integer> centsByKind = new HashMap<>();

    boolean setPrice(String kind, int cents) {
        if (kind.isEmpty() || cents < 0) {
            return false;
        }
        centsByKind.put(kind, cents);
        return true;
    }

    long priceOf(List<Seat> seats) {
        long total = 0;
        for (Seat seat : seats) {
            total += centsByKind.getOrDefault(seat.kind, 0);
        }
        return total;
    }
}
