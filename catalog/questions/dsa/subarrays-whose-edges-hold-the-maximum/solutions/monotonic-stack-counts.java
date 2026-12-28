class Solution {
    public long numberOfSubarrays(int[] nums) {
        long total = 0;
        // The stack is two arrays: entry k is values[k] and copies[k]. Values fall from bottom to top.
        int[] values = new int[nums.length];
        long[] copies = new long[nums.length];
        int size = 0;
        for (int x : nums) {
            while (size > 0 && values[size - 1] < x) {
                size--;  // x blocks every copy of this value for good
            }
            long pairs = 0;
            if (size > 0 && values[size - 1] == x) {
                pairs = copies[size - 1];
                copies[size - 1]++;
            } else {
                values[size] = x;
                copies[size] = 1;
                size++;
            }
            long added = pairs + 1;  // one subarray for each earlier copy, and the element alone
            total += added;
        }
        return total;
    }
}
