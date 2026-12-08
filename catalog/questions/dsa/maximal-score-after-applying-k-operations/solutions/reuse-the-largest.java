import java.util.*;

class Solution {
    public long maxKelements(int[] nums, int k) {
        PriorityQueue<Integer> heap = new PriorityQueue<>(Collections.reverseOrder());
        for (int x : nums) heap.add(x);
        long score = 0;
        for (int i = 0; i < k; i++) {
            int top = heap.poll();
            score += top;
            heap.add((top + 2) / 3);
        }
        return score;
    }
}
