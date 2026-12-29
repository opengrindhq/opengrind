class Solution {
    public int[] pathLengths(int[] nums, int maxDiff, int[][] queries) {
        int n = nums.length;
        // far[i] is the last node one edge can reach from i. Values are sorted, so that is a run.
        int[] far = new int[n];
        int j = 0;
        for (int i = 0; i < n; i++) {
            j = Math.max(j, i);
            int limit = nums[i] + maxDiff;
            while (j + 1 < n && nums[j + 1] <= limit) j++;
            far[i] = j;
        }
        int[] answers = new int[queries.length];
        for (int t = 0; t < queries.length; t++) {
            int u = queries[t][0], v = queries[t][1];
            if (u > v) { int tmp = u; u = v; v = tmp; }
            int cur = u, steps = 0;
            while (cur < v) {
                steps++;
                int landing = far[cur];
                if (landing == cur) {
                    // No edge goes past this node, so v is out of reach.
                    steps = -1;
                    break;
                }
                cur = landing;
            }
            answers[t] = steps;
        }
        return answers;
    }
}
