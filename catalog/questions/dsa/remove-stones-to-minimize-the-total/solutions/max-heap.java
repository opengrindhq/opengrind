import java.util.Collections;
import java.util.PriorityQueue;

class Solution {
    public int minStoneSum(int[] piles, int k) {
        PriorityQueue<Integer> heap = new PriorityQueue<>(Collections.reverseOrder());
        for (int size : piles) heap.offer(size);
        for (int op = 0; op < k; op++) {
            int size = heap.poll();
            int removed = size / 2;
            int kept = size - removed;  // an odd pile keeps the larger part
            heap.offer(kept);
        }
        int total = 0;
        for (int size : heap) total += size;
        return total;
    }
}
