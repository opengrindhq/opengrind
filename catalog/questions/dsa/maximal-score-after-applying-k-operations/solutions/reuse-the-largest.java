import java.util.*;

class Solution {
    public long maxKelements(int[] nums, int k) {
        PriorityQueue<Integer> heap = new PriorityQueue<>(Collections.reverseOrder());
        for (int x : nums) heap.add(x);
        long score = 0;
        for (int move = 0; move < k; move++) {
            int largest = heap.poll();
            score += largest;
            int reduced = (largest + 2) / 3;  // a third, rounded up
            heap.add(reduced);
        }
        return score;
    }
}
