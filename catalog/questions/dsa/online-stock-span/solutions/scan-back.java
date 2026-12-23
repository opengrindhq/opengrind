import java.util.ArrayList;
import java.util.List;

class StockSpanner {
    private final List<Integer> prices = new ArrayList<>();

    public StockSpanner() {
    }

    public int next(int price) {
        prices.add(price);
        int span = 0;
        int i = prices.size() - 1;
        while (i >= 0 && prices.get(i) <= price) {
            span += 1;
            i -= 1;
        }
        return span;
    }
}
