import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.PriorityQueue;

class KthLargest {
    private final int k;
    // Every value so far, a max-heap: peek() is the largest.
    private final PriorityQueue<Integer> heap = new PriorityQueue<>(Collections.reverseOrder());

    public KthLargest(int k, int[] nums) {
        this.k = k;
        for (int x : nums) heap.offer(x);
    }

    public int add(int val) {
        heap.offer(val);
        List<Integer> popped = new ArrayList<>();
        for (int i = 0; i < k; i++) popped.add(heap.poll());
        // Later calls still need the popped values, so they all go back.
        for (int item : popped) heap.offer(item);
        return popped.get(k - 1);
    }
}
