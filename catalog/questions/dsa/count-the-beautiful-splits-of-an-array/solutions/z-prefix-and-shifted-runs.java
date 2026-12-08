class Solution {
    public int beautifulSplits(int[] nums) {
        int n = nums.length;
        if (n < 3) return 0;
        // z[i]: length of the common prefix of nums and nums[i:]
        int[] z = new int[n];
        z[0] = n;
        int left = 0, right = 0;
        for (int i = 1; i < n; i++) {
            if (i < right) z[i] = Math.min(right - i, z[i - left]);
            while (i + z[i] < n && nums[z[i]] == nums[i + z[i]]) z[i]++;
            if (i + z[i] > right) {
                left = i;
                right = i + z[i];
            }
        }
        boolean[] firstKind = new boolean[n];
        for (int a = 0; a < n; a++) firstKind[a] = z[a] >= a;
        long count = 0;
        // d is the length of nums2. run counts how many positions in a row the array matches its copy shifted by d.
        for (int d = 1; d < n - 1; d++) {
            int run = 0;
            for (int a = n - d - 1; a >= 1; a--) {
                run = (nums[a] == nums[a + d]) ? run + 1 : 0;
                // Counted once even when both rules hold.
                if (run >= d || (firstKind[a] && d >= a)) count++;
            }
        }
        return (int) count;
    }
}
