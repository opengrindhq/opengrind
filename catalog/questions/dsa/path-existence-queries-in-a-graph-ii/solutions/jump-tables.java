class Solution {
    public int[] pathLengths(int[] nums, int maxDiff, int[][] queries) {
        int n = nums.length;
        int levels = 1;
        while ((1 << levels) <= n) levels++;
        // far[i] is the last node one edge can reach from i. Values are sorted, so that is a run.
        int[] far = new int[n];
        int j = 0;
        for (int i = 0; i < n; i++) {
            if (j < i) j = i;
            int limit = nums[i] + maxDiff;
            while (j + 1 < n && nums[j + 1] <= limit) j++;
            far[i] = j;
        }
        // up[k][i] is where 2^k farthest jumps from i land.
        int[][] up = new int[levels][];
        up[0] = far;
        for (int level = 1; level < levels; level++) {
            int[] prev = up[level - 1];
            up[level] = new int[n];
            for (int i = 0; i < n; i++) up[level][i] = prev[prev[i]];
        }
        // Neighbours share a group exactly when one edge joins them.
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
                int size = 1 << k;
                int landing = up[k][cur];
                // Jump only while it stops before v. One more jump then reaches v.
                if (landing < v) { cur = landing; steps += size; }
            }
            answers[t] = steps + 1;
        }
        return answers;
    }
}
