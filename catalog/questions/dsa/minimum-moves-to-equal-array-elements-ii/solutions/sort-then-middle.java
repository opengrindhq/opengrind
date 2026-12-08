import java.util.Arrays;

class Solution {
    public long minMoves2(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        long target = ordered[ordered.length / 2];
        long total = 0;
        for (int x : ordered) total += Math.abs(x - target);
        return total;
    }
}
