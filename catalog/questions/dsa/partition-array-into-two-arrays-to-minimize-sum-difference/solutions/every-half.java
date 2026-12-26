class Solution {
    public int minimumDifference(int[] nums) {
        long total = 0;
        for (int x : nums) total += x;
        int n = nums.length / 2;
        // The positions of the first group, always in rising order.
        int[] first = new int[n];
        for (int i = 0; i < n; i++) first[i] = i;
        long best = -1;
        while (true) {
            long firstSum = 0;
            for (int i : first) firstSum += nums[i];
            long secondSum = total - firstSum;
            long gap = Math.abs(firstSum - secondSum);
            if (best < 0 || gap < best) best = gap;
            // Move on to the next choice: raise the last position that still can be raised.
            int p = n - 1;
            while (p >= 0 && first[p] == n + p) p--;
            if (p < 0) break;
            first[p]++;
            for (int q = p + 1; q < n; q++) first[q] = first[q - 1] + 1;
        }
        return (int) best;
    }
}
