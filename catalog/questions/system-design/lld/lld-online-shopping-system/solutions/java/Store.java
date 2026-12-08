import java.util.ArrayList;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/** The one place where carts, orders and the shelf change, so every rule is checked once. */
class Store {
    private final Catalog catalog = new Catalog();
    private final Pricing pricing = new Pricing();
    private final Map<String, Cart> carts = new LinkedHashMap<>();
    private final Map<String, Order> orders = new LinkedHashMap<>();

    boolean addProduct(String sku, long price, int stock) {
        return catalog.add(sku, price, stock);
    }

    boolean restock(String sku, int qty) {
        return catalog.restock(sku, qty);
    }

    boolean setPrice(String sku, long price) {
        return catalog.setPrice(sku, price);
    }

    int stock(String sku) {
        return catalog.stockOf(sku);
    }

    boolean addToCart(String shopper, String sku, int qty) {
        Product product = catalog.find(sku);
        if (shopper.isEmpty() || product == null || qty <= 0) return false;
        Cart cart = carts.get(shopper);
        if (cart != null && cart.held) return false;
        long wanted = (cart == null ? 0 : cart.quantity(sku)) + (long) qty;
        if (wanted > product.stock) return false;
        if (cart == null) {
            cart = new Cart(shopper);
            carts.put(shopper, cart);
        }
        cart.lines.merge(sku, qty, Integer::sum);
        return true;
    }

    boolean removeFromCart(String shopper, String sku) {
        Cart cart = carts.get(shopper);
        if (cart == null || cart.held || !cart.lines.containsKey(sku)) return false;
        cart.lines.remove(sku);
        return true;
    }

    List<String> cartLines(String shopper) {
        List<String> out = new ArrayList<>();
        Cart cart = carts.get(shopper);
        if (cart != null) {
            for (Map.Entry<String, Integer> line : cart.lines.entrySet()) {
                out.add(line.getKey() + " " + line.getValue());
            }
        }
        return out;
    }

    long cartTotal(String shopper) {
        Cart cart = carts.get(shopper);
        return cart == null ? 0 : pricing.total(cart, catalog);
    }

    Order checkout(String shopper) {
        Cart cart = carts.get(shopper);
        if (cart == null || cart.lines.isEmpty()) return null;
        if (!cart.held && !catalog.reserve(cart.lines)) return null;
        String id = "O-" + (orders.size() + 1);
        Order order = new Order(id, new LinkedHashMap<>(cart.lines), pricing.total(cart, catalog));
        orders.put(id, order);
        cart.lines.clear();
        cart.held = false;
        return order;
    }

    Order orderOf(String id) {
        return orders.get(id);
    }

    boolean cancelOrder(String id) {
        Order order = orders.get(id);
        if (order == null || !"paid".equals(order.status)) return false;
        catalog.release(order.lines);
        order.status = "cancelled";
        return true;
    }

    boolean setPercentOff(String sku, int percent) {
        if (catalog.find(sku) == null || percent < 0 || percent > 100) return false;
        pricing.setRule(sku, percent == 0 ? null : new PercentOff(percent));
        return true;
    }

    boolean setBuyGetOne(String sku, int buy) {
        if (catalog.find(sku) == null || buy < 0) return false;
        pricing.setRule(sku, buy == 0 ? null : new BuyGetOne(buy));
        return true;
    }

    boolean setSpendOff(long minCents, long offCents) {
        if (minCents < 0 || offCents < 0) return false;
        pricing.setSpendOff(minCents, offCents);
        return true;
    }

    boolean holdCart(String shopper, long now, int holdMinutes) {
        Cart cart = carts.get(shopper);
        if (cart == null || cart.lines.isEmpty() || cart.held || holdMinutes < 1) return false;
        if (!catalog.reserve(cart.lines)) return false;
        cart.held = true;
        cart.heldUntil = now + holdMinutes;
        return true;
    }

    int releaseExpired(long now) {
        int released = 0;
        for (Cart cart : carts.values()) {
            if (cart.held && cart.heldUntil <= now) {
                catalog.release(cart.lines);
                cart.held = false;
                released++;
            }
        }
        return released;
    }
}
