import java.util.HashMap;
import java.util.Map;

/** One restaurant and its menu of prices. */
class Restaurant {
    final String name;
    private final Map<String, Integer> menu = new HashMap<>();

    Restaurant(String name) {
        this.name = name;
    }

    boolean addItem(String item, int cents) {
        if (item.isEmpty() || cents <= 0 || menu.containsKey(item)) return false;
        menu.put(item, cents);
        return true;
    }

    boolean has(String item) {
        return menu.containsKey(item);
    }

    int price(String item) {
        return menu.get(item);
    }
}
