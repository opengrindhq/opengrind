import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** The levels at or below which an ingredient counts as low. */
class LowStockWatch {
    private final Map<String, Integer> thresholds = new HashMap<>();

    boolean set(String ingredient, int level) {
        if (ingredient.isEmpty() || level < 0) {
            return false;
        }
        thresholds.put(ingredient, level);
        return true;
    }

    List<String> low(Stock stock) {
        List<String> low = new ArrayList<>();
        for (Map.Entry<String, Integer> watched : thresholds.entrySet()) {
            if (stock.level(watched.getKey()) <= watched.getValue()) {
                low.add(watched.getKey());
            }
        }
        Collections.sort(low);
        return low;
    }
}
