class Solution {
    public String isStable(int[] values, int[] parent) {
        int n = values.length;
        List<List<Integer>> children = new ArrayList<>();
        for (int i = 0; i < n; i++) children.add(new ArrayList<>());
        int root = -1;
        for (int i = 0; i < n; i++) {
            if (parent[i] == -1) root = i;
            else children.get(parent[i]).add(i);
        }
        int[] order = new int[n];
        int m = 0;
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            int u = stack.pop();
            order[m++] = u;
            for (int c : children.get(u)) stack.push(c);
        }
        long[] subSum = new long[n];
        long[] subCnt = new long[n];
        for (int i = 0; i < n; i++) {
            subSum[i] = values[i];
            subCnt[i] = 1;
        }
        for (int k = n - 1; k >= 0; k--) {
            int u = order[k];
            long dCnt = subCnt[u] - 1;
            long dSum = subSum[u] - values[u];
            if (dCnt > 0 && (long) values[u] * dCnt <= dSum) return "UNSTABLE";
            if (parent[u] != -1) {
                subSum[parent[u]] += subSum[u];
                subCnt[parent[u]] += subCnt[u];
            }
        }
        return "STABLE";
    }
}
