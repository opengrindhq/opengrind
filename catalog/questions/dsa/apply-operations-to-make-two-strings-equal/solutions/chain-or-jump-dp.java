class Solution {
    public int minOperations(String s1, String s2, int x) {
        int n = s1.length();
        int[] diffs = new int[n];
        int k = 0;
        for (int i = 0; i < n; i++) {
            if (s1.charAt(i) != s2.charAt(i)) diffs[k++] = i;
        }
        if (k % 2 == 1) return -1;
        int pairs = k / 2;
        int bill = pairs * x;  // every pair cleared by a flip costing x
        // saving[j]: the most taken off the bill using only the first j differences.
        int[] saving = new int[k + 1];
        for (int j = 2; j <= k; j++) {
            int left = diffs[j - 2];
            int right = diffs[j - 1];
            int gap = right - left;
            int refund = Math.max(0, x - gap);
            int joined = saving[j - 2] + refund;
            int skipped = saving[j - 1];
            int most = Math.max(skipped, joined);
            saving[j] = most;
        }
        return bill - saving[k];
    }
}
