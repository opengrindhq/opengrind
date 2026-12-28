class Solution {
    public int longestSubarraySumAtMostK(int[] nums, int k) {
        int best = 0;
        long total = 0;
        long[] values = new long[nums.length + 1];  // kept totals, each higher than every total before it, so sorted
        int[] starts = new int[nums.length + 1];    // the start position for each kept total
        int size = 1;                               // both lists begin with one kept entry: total 0 at position 0
        for (int end = 1; end <= nums.length; end++) {
            total += nums[end - 1];
            long target = total - k;  // the total at the start must be at least this
            int pos = 0, high = size;  // pos ends at the earliest kept start that is high enough
            while (pos < high) {
                int mid = (pos + high) >>> 1;
                if (values[mid] < target) pos = mid + 1; else high = mid;
            }
            int length = 0;
            if (pos < size) {
                int start = starts[pos];
                length = end - start;
            }
            best = Math.max(best, length);
            if (total > values[size - 1]) {
                values[size] = total;
                starts[size] = end;
                size++;
            }
        }
        return best;
    }
}
