class Solution {
    public int bestRotation(int[] nums) {
        int n = nums.length;
        // marks[k] is how the number of blocked entries changes from rotation k - 1 to rotation k.
        // marks[n] is a spare box for runs that end at the last rotation. It is never read.
        int[] marks = new int[n + 1];
        for (int i = 0; i < n; i++) {
            int value = nums[i];
            if (value == 0) continue;
            // The blocked rotations are the `value` rotations that end at i, counted around the circle.
            int start = (i - value + 1 + n) % n;
            int after = i + 1;
            if (start <= i) {
                marks[start]++;
                marks[after]--;
            } else {
                // The run wraps: one piece from start to the last rotation, one from 0 to i.
                marks[start]++;
                marks[n]--;
                marks[0]++;
                marks[after]--;
            }
        }
        int blocked = 0, bestK = 0, fewest = Integer.MAX_VALUE;
        for (int k = 0; k < n; k++) {
            blocked += marks[k];
            // Only fewer replaces the best, so a tie keeps the smaller rotation.
            if (blocked < fewest) {
                fewest = blocked;
                bestK = k;
            }
        }
        return bestK;
    }
}
