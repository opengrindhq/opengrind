class Solution {
    public long minMoves(int[] nums, int k) {
        int count = 0;
        for (int x : nums) count += x;
        // The one at position p has `seen` ones before it, so the other cells before it are zeros.
        long[] zeros = new long[count];
        int seen = 0;
        for (int p = 0; p < nums.length; p++) {
            if (nums[p] == 1) {
                zeros[seen] = p - seen;
                seen++;
            }
        }
        long[] pref = new long[count + 1]; // pref[j] is the total of the first j counts
        for (int j = 0; j < count; j++) pref[j + 1] = pref[j] + zeros[j];

        long best = Long.MAX_VALUE;
        for (int i = 0; i + k <= count; i++) {
            int mid = i + k / 2;
            long level = zeros[mid]; // the middle one stays where it is
            int leftCount = mid - i;
            int rightCount = i + k - 1 - mid;
            long leftSum = pref[mid] - pref[i];
            long rightSum = pref[i + k] - pref[mid + 1];
            long left = level * leftCount - leftSum; // swaps for the ones before the middle
            long right = rightSum - level * rightCount; // swaps for the ones after it
            best = Math.min(best, left + right);
        }
        return best;
    }
}
