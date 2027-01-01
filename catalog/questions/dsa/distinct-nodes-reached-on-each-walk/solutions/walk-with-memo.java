class Solution {
    public int[] countVisitedNodes(int[] edges) {
        int n = edges.length;
        int[] answer = new int[n];
        int[] state = new int[n]; // 0 unseen, 1 on the current walk, 2 finished
        int[] path = new int[n];
        for (int start = 0; start < n; start++) {
            if (state[start] != 0) continue;
            int len = 0;
            int node = start;
            while (state[node] == 0) {
                state[node] = 1;
                path[len++] = node;
                node = edges[node];
            }
            int end = len;
            if (state[node] == 1) {
                int idx = 0;
                while (path[idx] != node) idx++;
                int loop = len - idx;
                for (int k = idx; k < len; k++) {
                    answer[path[k]] = loop;
                    state[path[k]] = 2;
                }
                end = idx;
            }
            for (int k = end - 1; k >= 0; k--) {
                int v = path[k];
                int after = edges[v];
                answer[v] = answer[after] + 1;
                state[v] = 2;
            }
        }
        return answer;
    }
}
