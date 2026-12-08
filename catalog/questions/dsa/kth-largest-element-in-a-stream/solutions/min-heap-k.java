import java.util.PriorityQueue;

class KthLargest {
    private final int k;
    // The k largest values so far; peek() is the smallest of them.
    private final PriorityQueue<Integer> top = new PriorityQueue<>();

    public KthLargest(int k, int[] nums) {
        this.k = k;
        for (int x : nums) add(x);
    }

    public int add(int val) {
        if (top.size() < k) {
            top.offer(val);
        } else if (val > top.peek()) {
            top.poll();
            top.offer(val);
        }
        return top.peek();
    }
}
