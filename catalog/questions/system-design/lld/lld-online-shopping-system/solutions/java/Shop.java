import java.util.List;

/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class Shop {
    private final Store store = new Store();

    public Shop() {
    }

    public boolean addProduct(String sku, long priceCents, int stock) {
        return store.addProduct(sku, priceCents, stock);
    }

    public boolean restock(String sku, int qty) {
        return store.restock(sku, qty);
    }

    public int stock(String sku) {
        return store.stock(sku);
    }

    public boolean addToCart(String shopper, String sku, int qty) {
        return store.addToCart(shopper, sku, qty);
    }

    public boolean removeFromCart(String shopper, String sku) {
        return store.removeFromCart(shopper, sku);
    }

    public List<String> cartLines(String shopper) {
        return store.cartLines(shopper);
    }

    public long cartTotal(String shopper) {
        return store.cartTotal(shopper);
    }

    public boolean setPrice(String sku, long priceCents) {
        return store.setPrice(sku, priceCents);
    }

    public String checkout(String shopper) {
        Order order = store.checkout(shopper);
        return order == null ? "" : order.id;
    }

    public long orderTotal(String order) {
        Order found = store.orderOf(order);
        return found == null ? 0 : found.total;
    }

    public String orderStatus(String order) {
        Order found = store.orderOf(order);
        return found == null ? "" : found.status;
    }

    public boolean cancelOrder(String order) {
        return store.cancelOrder(order);
    }

    public boolean setPercentOff(String sku, int percent) {
        return store.setPercentOff(sku, percent);
    }

    public boolean setBuyGetOne(String sku, int buy) {
        return store.setBuyGetOne(sku, buy);
    }

    public boolean setSpendOff(long minCents, long offCents) {
        return store.setSpendOff(minCents, offCents);
    }

    public boolean holdCart(String shopper, long now, int holdMinutes) {
        return store.holdCart(shopper, now, holdMinutes);
    }

    public int releaseExpired(long now) {
        return store.releaseExpired(now);
    }
}
