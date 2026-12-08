class Solution {
    public int lengthOfLis(int[] nums) {
        // ends[k] is the smallest value that can end a rising run of length k + 1.
        int[] ends = new int[nums.length];
        int size = 0;
        for (int x : nums) {
            int lo = 0, hi = size;
            while (lo < hi) {
                int mid = (lo + hi) >>> 1;
                if (ends[mid] < x) {
                    lo = mid + 1;
                } else {
                    hi = mid;
                }
            }
            ends[lo] = x;
            if (lo == size) {
                size++;
            }
        }
        return size;
    }
}
