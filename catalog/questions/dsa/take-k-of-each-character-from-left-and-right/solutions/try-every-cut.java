class Solution {
    public int takeCharacters(String s, int k) {
        int n = s.length();
        int[][] prefix = new int[n + 1][3];
        for (int i = 0; i < n; i++) {
            for (int c = 0; c < 3; c++) prefix[i + 1][c] = prefix[i][c];
            prefix[i + 1][s.charAt(i) - 'a']++;
        }
        int best = n + 1;
        for (int left = 0; left <= n; left++) {
            // The fewest from the right that is enough with this many from the left. n + 1 means none is.
            int needRight = n + 1;
            for (int right = 0; right <= n - left; right++) {
                boolean enough = true;
                for (int c = 0; c < 3; c++) {
                    int taken = prefix[left][c] + prefix[n][c] - prefix[n - right][c];
                    if (taken < k) enough = false;
                }
                if (enough) needRight = Math.min(needRight, right);
            }
            int firstRight = n - needRight;
            int minutes = left + n - firstRight;
            best = Math.min(best, minutes);
        }
        return best > n ? -1 : best;
    }
}
