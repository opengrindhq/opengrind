class Solution {
    public int minDeletionSize(String[] strs) {
        int n = strs.length, m = strs[0].length();
        boolean[] open = new boolean[n - 1];  // open[i]: words i and i + 1 are not yet in order
        Arrays.fill(open, true);
        int deleted = 0;
        for (int c = 0; c < m; c++) {
            boolean breaks = false;
            for (int i = 0; i + 1 < n; i++)
                if (open[i] && strs[i].charAt(c) > strs[i + 1].charAt(c)) breaks = true;
            if (breaks) {
                deleted++;
                continue;
            }
            for (int i = 0; i + 1 < n; i++)
                if (strs[i].charAt(c) < strs[i + 1].charAt(c)) open[i] = false;
        }
        return deleted;
    }
}
