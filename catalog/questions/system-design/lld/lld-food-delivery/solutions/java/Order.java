import java.util.HashSet;
import java.util.List;
import java.util.Set;

/** One order: what was bought, where it is in its lifecycle, who carries it and which offer it uses. */
class Order {
    final String id;
    final String customer;
    final String restaurant;
    final List<String> items;
    final long subtotal;
    String status = Lifecycle.PLACED;
    Rider rider = null;
    Offer offer = null;
    final Set<String> droppedBy = new HashSet<>();

    Order(String id, String customer, String restaurant, List<String> items, long subtotal) {
        this.id = id;
        this.customer = customer;
        this.restaurant = restaurant;
        this.items = items;
        this.subtotal = subtotal;
    }

    boolean move(String action) {
        String after = Lifecycle.next(status, action);
        if (after == null) return false;
        status = after;
        return true;
    }

    boolean canTakeRider() {
        return status.equals(Lifecycle.ACCEPTED) || status.equals(Lifecycle.PREPARED);
    }

    boolean useOffer(Offer chosen) {
        if (offer != null || !status.equals(Lifecycle.PLACED)) return false;
        offer = chosen;
        return true;
    }
}
