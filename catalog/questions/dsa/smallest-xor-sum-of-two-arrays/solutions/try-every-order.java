class Solution {
    private int[] nums1, nums2;
    private int n, best;
    private boolean[] used;
    private int[] order;  // order[i]: the nums2 value paired with nums1[i]
    private int[] added;  // added[i]: the XOR of that pair
    private int[] sums;   // sums[i]: the total of the first i pairs

    public int smallestXorSum(int[] nums1, int[] nums2) {
        this.nums1 = nums1;
        this.nums2 = nums2;
        n = nums1.length;
        used = new boolean[n];
        order = new int[n];
        added = new int[n];
        sums = new int[n + 1];
        best = Integer.MAX_VALUE;
        place(0);
        return best;
    }

    private void place(int i) {
        if (i == n) {
            int total = sums[n];
            int least = Math.min(best, total);
            best = least;
            return;
        }
        for (int j = 0; j < n; j++) {
            if (!used[j]) {
                used[j] = true;
                order[i] = nums2[j];
                added[i] = nums1[i] ^ nums2[j];
                sums[i + 1] = sums[i] + added[i];
                place(i + 1);
                used[j] = false;
            }
        }
    }
}
