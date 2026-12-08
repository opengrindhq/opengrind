import java.util.HashMap;
import java.util.Map;

/** The money taken and the cups sold. */
class Sales {
    private long revenue = 0;
    private final Map<String, Integer> counts = new HashMap<>();

    void record(String drink, int price) {
        revenue += price;
        counts.put(drink, count(drink) + 1);
    }

    long total() {
        return revenue;
    }

    int count(String drink) {
        return counts.getOrDefault(drink, 0);
    }
}
