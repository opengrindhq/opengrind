import java.util.ArrayDeque;
import java.util.Deque;

class StockSpanner {
    // Each entry is {price, span it covers}. Prices strictly decrease from bottom to top.
    private final Deque<int[]> stack = new ArrayDeque<>();

    public StockSpanner() {
    }

    public int next(int price) {
        int span = 1;
        // Runs that today covers are absorbed into today's run, so they are never needed again.
        while (!stack.isEmpty() && stack.peekLast()[0] <= price) {
            int days = stack.pollLast()[1];
            span += days;
        }
        stack.addLast(new int[]{price, span});
        return span;
    }
}
