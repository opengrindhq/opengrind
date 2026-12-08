import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** Owns both sides, every order ever accepted and the trade log, and does the matching. */
class OrderBook {
    private final BookSide buys = new BookSide(true);
    private final BookSide sells = new BookSide(false);
    private final Map<String, Order> orders = new HashMap<>();
    private final List<Trade> trades = new ArrayList<>();

    Order submit(String id, String side, long price, long quantity, String kindName) {
        OrderKind kind = kindNamed(kindName);
        boolean validSide = Order.BUY.equals(side) || Order.SELL.equals(side);
        if (id.isEmpty() || orders.containsKey(id) || !validSide || price <= 0 || quantity <= 0 || kind == null) {
            return null;
        }
        Order order = new Order(id, side, price, quantity);
        orders.put(id, order);
        kind.submit(this, order);
        return order;
    }

    private static OrderKind kindNamed(String name) {
        switch (name) {
            case "limit":
                return new Limit();
            case "ioc":
                return new ImmediateOrCancel();
            case "fok":
                return new FillOrKill();
            default:
                return null;
        }
    }

    long match(Order order) {
        BookSide opposite = order.isBuy() ? sells : buys;
        long done = 0;
        while (order.remaining() > 0) {
            PriceLevel level = opposite.best();
            if (level == null || !acceptable(order, level.price)) {
                break;
            }
            Order resting = level.first();
            long quantity = Math.min(order.remaining(), resting.remaining());
            resting.fill(quantity);
            order.fill(quantity);
            done += quantity;
            if (order.isBuy()) {
                trades.add(new Trade(order.id, resting.id, quantity, level.price));
            } else {
                trades.add(new Trade(resting.id, order.id, quantity, level.price));
            }
            if (resting.remaining() == 0) {
                opposite.remove(resting);
            }
        }
        return done;
    }

    long available(Order order) {
        BookSide opposite = order.isBuy() ? sells : buys;
        long total = 0;
        for (PriceLevel level : opposite.ordered()) {
            if (!acceptable(order, level.price)) {
                break;
            }
            total += level.quantity();
            if (total >= order.remaining()) {
                return order.remaining();
            }
        }
        return total;
    }

    void rest(Order order) {
        (order.isBuy() ? buys : sells).add(order);
    }

    boolean cancel(String id) {
        Order order = orders.get(id);
        if (order == null || order.remaining() == 0) {
            return false;
        }
        (order.isBuy() ? buys : sells).remove(order);
        order.cancel();
        return true;
    }

    boolean reduceTo(String id, long quantity) {
        Order order = orders.get(id);
        if (order == null || order.remaining() == 0 || quantity < 1 || quantity >= order.remaining()) {
            return false;
        }
        order.reduceTo(quantity);
        return true;
    }

    Order order(String id) {
        return orders.get(id);
    }

    long bestBid() {
        PriceLevel level = buys.best();
        return level == null ? 0 : level.price;
    }

    long bestAsk() {
        PriceLevel level = sells.best();
        return level == null ? 0 : level.price;
    }

    List<String> depth(String side, int count) {
        BookSide bookSide = Order.BUY.equals(side) ? buys : Order.SELL.equals(side) ? sells : null;
        if (bookSide == null || count <= 0) {
            return new ArrayList<>();
        }
        return bookSide.depth(count);
    }

    List<String> tradeLines() {
        List<String> lines = new ArrayList<>();
        for (Trade trade : trades) {
            lines.add(trade.line());
        }
        return lines;
    }

    private static boolean acceptable(Order order, long levelPrice) {
        return order.isBuy() ? levelPrice <= order.price : levelPrice >= order.price;
    }
}
