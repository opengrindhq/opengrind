import java.util.LinkedHashMap;
import java.util.Map;

class Cart {
    final String shopper;
    final Map<String, Integer> lines = new LinkedHashMap<>();
    boolean held = false;
    long heldUntil = 0;

    Cart(String shopper) {
        this.shopper = shopper;
    }

    int quantity(String sku) {
        return lines.getOrDefault(sku, 0);
    }
}
