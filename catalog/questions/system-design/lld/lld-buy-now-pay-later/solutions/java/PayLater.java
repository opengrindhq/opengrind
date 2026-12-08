/** The class the tests call. It only passes calls along to the shop. */
class PayLater {
    private final Shop shop = new Shop();

    public PayLater() {
    }

    public boolean registerUser(String user, long limit) {
        return shop.registerUser(user, limit);
    }

    public boolean addItem(String item, long price, int count) {
        return shop.addItem(item, price, count);
    }

    public String buy(String user, String item, int qty, long at) {
        return shop.buy(user, item, qty, at);
    }

    public long availableCredit(String user) {
        return shop.availableCredit(user);
    }

    public int stock(String item) {
        return shop.stockOf(item);
    }

    public long pay(String user, long cents) {
        return shop.pay(user, cents);
    }

    public long dues(String user) {
        return shop.dues(user);
    }

    public String orderStatus(String order) {
        return shop.statusOf(order);
    }

    public int checkDefaults(long now) {
        return shop.checkDefaults(now);
    }

    public boolean isBlocked(String user) {
        return shop.isBlocked(user);
    }

    public int defaults(String user) {
        return shop.defaultsOf(user);
    }

    public void setBlockAfter(int count) {
        shop.setBlockAfter(count);
    }

    public void setLateFee(long cents) {
        shop.setLateFee(cents);
    }
}
