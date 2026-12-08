import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.TreeMap;

/** All the waiting orders of one side, by price, best price first. */
class BookSide {
    final boolean buy;
    private final TreeMap<Long, PriceLevel> levels;

    BookSide(boolean buy) {
        this.buy = buy;
        this.levels = new TreeMap<>(buy ? Comparator.<Long>reverseOrder() : Comparator.<Long>naturalOrder());
    }

    void add(Order order) {
        PriceLevel level = levels.get(order.price);
        if (level == null) {
            level = new PriceLevel(order.price);
            levels.put(order.price, level);
        }
        level.add(order);
    }

    void remove(Order order) {
        PriceLevel level = levels.get(order.price);
        level.remove(order);
        if (level.isEmpty()) {
            levels.remove(order.price);
        }
    }

    List<PriceLevel> ordered() {
        return new ArrayList<>(levels.values());
    }

    PriceLevel best() {
        return levels.isEmpty() ? null : levels.firstEntry().getValue();
    }

    List<String> depth(int count) {
        List<String> lines = new ArrayList<>();
        for (PriceLevel level : levels.values()) {
            if (lines.size() >= count) {
                break;
            }
            lines.add(level.price + "x" + level.quantity());
        }
        return lines;
    }
}
