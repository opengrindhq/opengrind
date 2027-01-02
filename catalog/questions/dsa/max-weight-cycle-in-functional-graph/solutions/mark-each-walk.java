class Solution {
    public int maxCycleWeight(int[] target, int[] weight) {
        int n = target.length;
        int[] owner = new int[n];
        Arrays.fill(owner, -1);
        int[] position = new int[n];
        int[] path = new int[n];
        long best = Long.MIN_VALUE;
        for (int start = 0; start < n; start++) {
            if (owner[start] != -1) continue;
            int len = 0;
            int node = start;
            while (owner[node] == -1) {
                owner[node] = start;
                position[node] = len;
                path[len++] = node;
                node = target[node];
            }
            if (owner[node] == start) {
                int first = position[node];
                long total = 0;
                for (int i = first; i < len; i++) total += weight[path[i]];
                best = Math.max(best, total);
            }
        }
        return (int) best;
    }
}
