class Solution {
    public long numberOfPairs(int[] nums1, int[] nums2, int diff) {
        final int offset = 20001;
        final int size = 40001;
        int[] tree = new int[size + 1];
        long count = 0;
        for (int p = 0; p < nums1.length; p++) {
            int gap = nums1[p] - nums2[p];
            int bound = Math.min(gap + diff, 20000);
            if (bound >= -20000) {
                for (int i = bound + offset; i > 0; i -= i & -i) count += tree[i];
            }
            for (int i = gap + offset; i <= size; i += i & -i) tree[i]++;
        }
        return count;
    }
}
