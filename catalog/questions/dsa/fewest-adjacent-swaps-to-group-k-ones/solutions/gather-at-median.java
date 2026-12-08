class Solution {
    public long minMoves(int[] nums, int k) {
        // The j-th one (from 0) has shifted position p - j; gathering makes a window's shifted positions equal.
        int count = 0;
        for (int x : nums) count += x;
        long[] adjusted = new long[count];
        int seen = 0;
        for (int i = 0; i < nums.length; i++) {
            if (nums[i] == 1) {
                adjusted[seen] = i - seen;
                seen++;
            }
        }
        long[] pref = new long[count + 1];
        for (int i = 0; i < count; i++) pref[i + 1] = pref[i] + adjusted[i];

        long best = Long.MAX_VALUE;
        for (int i = 0; i + k <= count; i++) {
            int mid = i + k / 2;
            long left = adjusted[mid] * (mid - i) - (pref[mid] - pref[i]);
            long right = (pref[i + k] - pref[mid + 1]) - adjusted[mid] * (i + k - 1 - mid);
            best = Math.min(best, left + right);
        }
        return best;
    }
}
