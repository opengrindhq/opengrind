class Solution {
    public long numberOfPairs(int[] nums1, int[] nums2, int diff) {
        final int offset = 20001;
        final int size = 40001;
        int[] tree = new int[size + 1];
        long count = 0;
        for (int j = 0; j < nums1.length; j++) {
            int gap = nums1[j] - nums2[j];
            int bound = Math.min(gap + diff, 20000);
            if (bound >= -20000) {
                for (int block = bound + offset; block > 0; block -= block & -block) count += tree[block];
            }
            for (int block = gap + offset; block <= size; block += block & -block) tree[block]++;
        }
        return count;
    }
}
