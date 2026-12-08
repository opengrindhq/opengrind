import java.util.ArrayList;
import java.util.List;

class Account {
    final String user;
    final long limit;
    final List<Order> orders = new ArrayList<>();
    int defaults = 0;

    Account(String user, long limit) {
        this.user = user;
        this.limit = limit;
    }

    long dues() {
        long sum = 0;
        for (Order order : orders) {
            sum += order.balance;
        }
        return sum;
    }

    long available() {
        return limit - dues();
    }
}
