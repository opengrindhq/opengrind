class Solution {
    public int minOperations(int[] nums1, int[] nums2) {
        long sum1 = 0, sum2 = 0;
        for (int x : nums1) sum1 += x;
        for (int x : nums2) sum2 += x;
        if (sum1 > sum2) {
            int[] swapped = nums1;
            nums1 = nums2;
            nums2 = swapped;
            long swappedSum = sum1;
            sum1 = sum2;
            sum2 = swappedSum;
        }
        // nums1 now has the smaller sum and will grow; nums2 will shrink.
        long gap = sum2 - sum1;
        // gains[g] counts the values with room g: changing one closes up to g of the gap.
        int[] gains = new int[6];
        for (int x : nums1) {
            int room = 6 - x;
            gains[room]++;
        }
        for (int x : nums2) {
            int room = x - 1;
            gains[room]++;
        }
        int ops = 0;
        for (int g = 5; g >= 1; g--) {
            while (gap > 0 && gains[g] > 0) {
                gap -= g;
                ops++;
                gains[g]--;
            }
        }
        return gap > 0 ? -1 : ops;
    }
}
