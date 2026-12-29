class Solution {
    public int minChanges(int[] nums, int k) {
        int n = nums.length;
        int pairs = n / 2;
        int[] gaps = new int[pairs];
        int[] reaches = new int[pairs];
        for (int i = 0; i < pairs; i++) {
            int low = Math.min(nums[i], nums[n - 1 - i]);
            int high = Math.max(nums[i], nums[n - 1 - i]);
            int gap = high - low;
            int keepHigh = high;    // keep the high value: the other can drop to 0, the widest gap this way
            int keepLow = k - low;  // keep the low value: the other can rise to k
            int reach = Math.max(keepHigh, keepLow);  // one change makes any gap from 0 up to this
            gaps[i] = gap;
            reaches[i] = reach;
        }
        int best = 2 * pairs;
        for (int x = 0; x <= k; x++) {
            int total = 0;
            for (int i = 0; i < pairs; i++) {
                // A pair costs 0 when its gap is x already, 1 when one change can make x, and 2 otherwise.
                total += gaps[i] == x ? 0 : x <= reaches[i] ? 1 : 2;
            }
            best = Math.min(best, total);
        }
        return best;
    }
}
