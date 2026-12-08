import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** The charges of one trade, in order, each already rounded to whole cents. */
class Breakdown {
    private final Map<String, Long> amounts = new LinkedHashMap<>();

    void add(String name, long cents) {
        amounts.put(name, cents);
    }

    long get(String name) {
        return amounts.getOrDefault(name, 0L);
    }

    long total() {
        long sum = 0;
        for (long cents : amounts.values()) sum += cents;
        return sum;
    }

    List<String> text() {
        List<String> out = new ArrayList<>();
        for (Map.Entry<String, Long> e : amounts.entrySet()) out.add(e.getKey() + " " + e.getValue());
        out.add("total " + total());
        return out;
    }
}
