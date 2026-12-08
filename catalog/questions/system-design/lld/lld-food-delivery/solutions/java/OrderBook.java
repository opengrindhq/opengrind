import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** Keeps the restaurants and the orders, and moves an order along its lifecycle. */
class OrderBook {
    private final Map<String, Restaurant> restaurants = new HashMap<>();
    private final Map<String, Order> orders = new HashMap<>();

    boolean addRestaurant(String name) {
        if (name.isEmpty() || restaurants.containsKey(name)) return false;
        restaurants.put(name, new Restaurant(name));
        return true;
    }

    boolean addItem(String restaurant, String item, int cents) {
        Restaurant shop = restaurants.get(restaurant);
        return shop != null && shop.addItem(item, cents);
    }

    Order place(String customer, String restaurant, List<String> items) {
        Restaurant shop = restaurants.get(restaurant);
        if (customer.isEmpty() || shop == null || items.isEmpty()) return null;
        long subtotal = 0;
        for (String item : items) {
            if (!shop.has(item)) return null;
            subtotal += shop.price(item);
        }
        String id = "O-" + (orders.size() + 1);
        Order order = new Order(id, customer, restaurant, new ArrayList<>(items), subtotal);
        orders.put(id, order);
        return order;
    }

    Order find(String id) {
        return orders.get(id);
    }

    boolean move(String id, String action) {
        Order order = orders.get(id);
        return order != null && order.move(action);
    }
}
