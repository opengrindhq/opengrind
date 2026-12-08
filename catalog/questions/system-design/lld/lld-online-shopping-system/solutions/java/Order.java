import java.util.Map;

class Order {
    final String id;
    final Map<String, Integer> lines;
    final long total;
    String status = "paid";

    Order(String id, Map<String, Integer> lines, long total) {
        this.id = id;
        this.lines = lines;
        this.total = total;
    }
}
