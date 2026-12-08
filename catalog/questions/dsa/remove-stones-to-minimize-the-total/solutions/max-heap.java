import java.util.Collections;
import java.util.PriorityQueue;

class Solution {
    public int minStoneSum(int[] piles, int k) {
        PriorityQueue<Integer> heap = new PriorityQueue<>(Collections.reverseOrder());
        for (int p : piles) heap.offer(p);
        for (int i = 0; i < k; i++) {
            int top = heap.poll();
            // Removing floor(top / 2) leaves top - top / 2 stones in the pile.
            heap.offer(top - top / 2);
        }
        int total = 0;
        for (int p : heap) total += p;
        return total;
    }
}
