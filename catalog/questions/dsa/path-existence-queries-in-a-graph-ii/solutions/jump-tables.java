class Solution {
    public int[] pathLengths(int[] nums, int maxDiff, int[][] queries) {
        int n = nums.length;
        int levels = 1;
        while ((1 << levels) <= n) levels++;
        int[] far = new int[n];
        int j = 0;
        for (int i = 0; i < n; i++) {
            if (j < i) j = i;
            while (j + 1 < n && nums[j + 1] - nums[i] <= maxDiff) j++;
            far[i] = j;
        }
        int[][] up = new int[levels][];
        up[0] = far;
        for (int k = 1; k < levels; k++) {
            up[k] = new int[n];
            for (int i = 0; i < n; i++) up[k][i] = up[k - 1][up[k - 1][i]];
        }
        int[] group = new int[n];
        for (int i = 1; i < n; i++)
            group[i] = far[i - 1] >= i ? group[i - 1] : group[i - 1] + 1;
        int[] answers = new int[queries.length];
        for (int t = 0; t < queries.length; t++) {
            int u = queries[t][0], v = queries[t][1];
            if (u > v) { int tmp = u; u = v; v = tmp; }
            if (u == v) { answers[t] = 0; continue; }
            if (group[u] != group[v]) { answers[t] = -1; continue; }
            int cur = u, steps = 0;
            for (int k = levels - 1; k >= 0; k--) {
                if (up[k][cur] < v) { cur = up[k][cur]; steps += 1 << k; }
            }
            answers[t] = steps + 1;
        }
        return answers;
    }
}
