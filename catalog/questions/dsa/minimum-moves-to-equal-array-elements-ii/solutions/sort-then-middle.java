import java.util.Arrays;

class Solution {
    public long minMoves2(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int middle = ordered.length / 2;
        long target = ordered[middle]; // as many positions before it as after, or one more before
        long total = 0;
        for (int x : ordered) {
            long walk = Math.abs(x - target);
            total += walk;
        }
        return total;
    }
}
