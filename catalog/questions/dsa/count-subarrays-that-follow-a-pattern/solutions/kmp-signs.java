class Solution {
    public int countMatchingSubarrays(int[] nums, int[] pattern) {
        // Only the direction of each step matters: -1, 0 or 1.
        int n = nums.length;
        int[] signs = new int[n - 1];
        for (int i = 0; i + 1 < n; i++) {
            signs[i] = Integer.compare(nums[i + 1], nums[i]);
        }
        int m = pattern.length;
        // fail[i]: the length of the longest proper prefix of the pattern that also ends at position i.
        int[] fail = new int[m];
        int k = 0;
        for (int i = 1; i < m; i++) {
            while (k > 0 && pattern[i] != pattern[k]) k = fail[k - 1];
            if (pattern[i] == pattern[k]) k++;
            fail[i] = k;
        }
        int count = 0;
        k = 0;
        for (int s : signs) {
            while (k > 0 && s != pattern[k]) k = fail[k - 1];
            if (s == pattern[k]) k++;
            if (k == m) {
                count++;
                k = fail[k - 1];
            }
        }
        return count;
    }
}
