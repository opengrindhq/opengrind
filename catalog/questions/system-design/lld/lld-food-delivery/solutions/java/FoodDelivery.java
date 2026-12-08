import java.util.ArrayList;
import java.util.List;

/** The class the tests call. It only passes calls along and turns "nothing" into each method's answer. */
class FoodDelivery {
    private final OrderBook book = new OrderBook();
    private final Dispatch dispatch = new Dispatch();
    private final Pricing pricing = new Pricing();

    public FoodDelivery() {
    }

    public boolean addRestaurant(String name) {
        return book.addRestaurant(name);
    }

    public boolean addItem(String restaurant, String item, int cents) {
        return book.addItem(restaurant, item, cents);
    }

    public String placeOrder(String customer, String restaurant, List<String> items) {
        Order order = book.place(customer, restaurant, items);
        return order == null ? "" : order.id;
    }

    public boolean accept(String order) {
        return book.move(order, "accept");
    }

    public boolean ready(String order) {
        return book.move(order, "ready");
    }

    public String status(String order) {
        Order found = book.find(order);
        return found == null ? "" : found.status;
    }

    public boolean addRider(String name) {
        return dispatch.addRider(name);
    }

    public String assign(String order) {
        Order found = book.find(order);
        return found == null ? "" : riderName(dispatch.assign(found));
    }

    public boolean pickUp(String order) {
        Order found = book.find(order);
        return found != null && dispatch.pickUp(found);
    }

    public boolean deliver(String order) {
        Order found = book.find(order);
        return found != null && dispatch.deliver(found);
    }

    public String riderOf(String order) {
        Order found = book.find(order);
        return found == null ? "" : riderName(found.rider);
    }

    public List<String> freeRiders() {
        return dispatch.freeNames();
    }

    public void setTax(int bp) {
        pricing.setTax(bp);
    }

    public void setDeliveryFee(int cents) {
        pricing.setDeliveryFee(cents);
    }

    public boolean addOffer(String code, int percent, int capCents) {
        return pricing.addOffer(code, percent, capCents);
    }

    public boolean applyOffer(String order, String code) {
        Order found = book.find(order);
        Offer offer = pricing.offer(code);
        return found != null && offer != null && found.useOffer(offer);
    }

    public long bill(String order) {
        Order found = book.find(order);
        return found == null ? -1 : pricing.bill(found).total;
    }

    public List<String> billLines(String order) {
        Order found = book.find(order);
        return found == null ? new ArrayList<>() : new ArrayList<>(pricing.bill(found).lines);
    }

    public String drop(String order) {
        Order found = book.find(order);
        return found == null ? "" : riderName(dispatch.drop(found));
    }

    private static String riderName(Rider rider) {
        return rider == null ? "" : rider.name;
    }
}
