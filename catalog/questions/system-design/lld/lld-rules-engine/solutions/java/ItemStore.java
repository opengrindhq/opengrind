import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** Keeps the records in the order they were added and totals them by owner and month. */
class ItemStore {
    private final Map<String, Item> items = new LinkedHashMap<>();

    boolean add(Item item) {
        if (item.id.isEmpty() || item.owner.isEmpty() || item.category.isEmpty() || item.month < 1 || items.containsKey(item.id)) {
            return false;
        }
        items.put(item.id, item);
        return true;
    }

    Item get(String id) {
        return items.get(id);
    }

    List<Item> all() {
        return new ArrayList<>(items.values());
    }

    long total(String owner, int month) {
        long sum = 0;
        for (Item item : items.values()) {
            if (!item.bad && item.owner.equals(owner) && item.month == month) {
                sum += item.cents;
            }
        }
        return sum;
    }
}
