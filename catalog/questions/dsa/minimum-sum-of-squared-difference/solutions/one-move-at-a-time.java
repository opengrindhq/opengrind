import java.util.Collections;
import java.util.PriorityQueue;

class Solution {
    public long minSumSquareDiff(int[] nums1, int[] nums2, int k1, int k2) {
        PriorityQueue<Long> heap = new PriorityQueue<>(Collections.reverseOrder());  // the largest gap comes out first
        for (int i = 0; i < nums1.length; i++) {
            long gap = Math.abs(nums1[i] - nums2[i]);
            heap.add(gap);
        }
        long moves = (long) k1 + k2;
        while (moves > 0 && heap.peek() > 0) {
            long top = heap.poll();
            long smaller = top - 1;
            heap.add(smaller);
            moves--;
        }
        long total = 0;
        for (long gap : heap) total += gap * gap;
        return total;
    }
}
