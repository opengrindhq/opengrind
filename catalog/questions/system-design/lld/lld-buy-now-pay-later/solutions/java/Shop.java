import java.util.LinkedHashMap;
import java.util.Map;

/** The one place where stock, accounts and orders change, so every rule is checked once. */
class Shop {
    static final int TERM_DAYS = 30;

    private final Map<String, Item> items = new LinkedHashMap<>();
    private final Map<String, Account> accounts = new LinkedHashMap<>();
    private final Map<String, Order> orders = new LinkedHashMap<>();
    private BlockPolicy blockPolicy = new MaxDefaults(3);
    private FeePolicy feePolicy = new FlatFee(0);

    boolean registerUser(String user, long limit) {
        if (user.isEmpty() || limit < 0 || accounts.containsKey(user)) return false;
        accounts.put(user, new Account(user, limit));
        return true;
    }

    boolean addItem(String name, long price, int count) {
        if (name.isEmpty() || price <= 0 || count < 0 || items.containsKey(name)) return false;
        items.put(name, new Item(name, price, count));
        return true;
    }

    String buy(String user, String itemName, int qty, long at) {
        Account account = accounts.get(user);
        Item item = items.get(itemName);
        if (account == null || item == null || qty <= 0 || blockPolicy.blocks(account)) return "";
        long total = item.price * qty;
        if (item.stock < qty || total > account.available()) return "";
        item.stock -= qty;
        Order order = new Order("O-" + (orders.size() + 1), user, total, at + TERM_DAYS);
        orders.put(order.id, order);
        account.orders.add(order);
        return order.id;
    }

    long availableCredit(String user) {
        Account account = accounts.get(user);
        return account == null ? 0 : account.available();
    }

    int stockOf(String itemName) {
        Item item = items.get(itemName);
        return item == null ? 0 : item.stock;
    }

    long pay(String user, long cents) {
        Account account = accounts.get(user);
        if (account == null || cents <= 0) return 0;
        long left = cents;
        for (Order order : account.orders) {
            if (left == 0) break;
            left -= order.pay(left);
        }
        return cents - left;
    }

    long dues(String user) {
        Account account = accounts.get(user);
        return account == null ? 0 : account.dues();
    }

    String statusOf(String orderId) {
        Order order = orders.get(orderId);
        return order == null ? "" : order.status();
    }

    int checkDefaults(long now) {
        int found = 0;
        for (Order order : orders.values()) {
            if (order.balance > 0 && !order.defaulted && now > order.due) {
                order.defaulted = true;
                order.balance += feePolicy.feeFor(order);
                accounts.get(order.user).defaults++;
                found++;
            }
        }
        return found;
    }

    boolean isBlocked(String user) {
        Account account = accounts.get(user);
        return account != null && blockPolicy.blocks(account);
    }

    int defaultsOf(String user) {
        Account account = accounts.get(user);
        return account == null ? 0 : account.defaults;
    }

    void setBlockAfter(int count) {
        if (count >= 1) blockPolicy = new MaxDefaults(count);
    }

    void setLateFee(long cents) {
        if (cents >= 0) feePolicy = new FlatFee(cents);
    }
}
