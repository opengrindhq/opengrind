class Solution {
    public String findTheString(int[][] lcp) {
        int n = lcp.length;
        int[] group = new int[n];
        Arrays.fill(group, -1);
        int groups = 0;
        for (int i = 0; i < n; i++) {
            if (group[i] >= 0) continue;
            if (groups == 26) return "";
            group[i] = groups;
            for (int j = i + 1; j < n; j++)
                if (group[j] < 0 && lcp[i][j] > 0) group[j] = groups;
            groups++;
        }
        int[] below = new int[n + 1];
        for (int i = n - 1; i >= 0; i--) {
            int[] row = new int[n + 1];
            for (int j = n - 1; j >= 0; j--)
                if (group[i] == group[j]) row[j] = below[j + 1] + 1;
            for (int j = 0; j < n; j++)
                if (row[j] != lcp[i][j]) return "";
            below = row;
        }
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < n; i++) sb.append((char) ('a' + group[i]));
        return sb.toString();
    }
}
