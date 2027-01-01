class Solution {
    public int[] maxGeneticDifference(int[] parents, int[][] queries) {
        final int BITS = 18;
        int n = parents.length;
        List<List<Integer>> children = new ArrayList<>();
        for (int i = 0; i < n; i++) children.add(new ArrayList<>());
        int root = 0;
        for (int node = 0; node < n; node++) {
            if (parents[node] == -1) root = node;
            else children.get(parents[node]).add(node);
        }
        List<List<int[]>> asks = new ArrayList<>();
        for (int i = 0; i < n; i++) asks.add(new ArrayList<>());
        for (int qi = 0; qi < queries.length; qi++) asks.get(queries[qi][0]).add(new int[] {queries[qi][1], qi});

        int size = n * BITS + 2;
        int[] left = new int[size];
        int[] right = new int[size];
        int[] count = new int[size];
        int freeNode = 1;
        int[] answers = new int[queries.length];
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            int node = stack.pop();
            if (node >= 0) {
                int cur = 0;
                for (int b = BITS - 1; b >= 0; b--) {
                    boolean one = ((node >> b) & 1) == 1;
                    int nxt = one ? right[cur] : left[cur];
                    if (nxt == 0) {
                        nxt = freeNode++;
                        if (one) right[cur] = nxt;
                        else left[cur] = nxt;
                    }
                    count[nxt]++;
                    cur = nxt;
                }
                for (int[] ask : asks.get(node)) {
                    int val = ask[0];
                    int qi = ask[1];
                    cur = 0;
                    int res = 0;
                    for (int b = BITS - 1; b >= 0; b--) {
                        int wantOne = 1 - ((val >> b) & 1);
                        int child = wantOne == 1 ? right[cur] : left[cur];
                        if (child != 0 && count[child] > 0) {
                            res |= 1 << b;
                            cur = child;
                        } else {
                            cur = wantOne == 1 ? left[cur] : right[cur];
                        }
                    }
                    answers[qi] = res;
                }
                stack.push(~node);
                for (int c : children.get(node)) stack.push(c);
            } else {
                int leaving = ~node;
                int cur = 0;
                for (int b = BITS - 1; b >= 0; b--) {
                    cur = ((leaving >> b) & 1) == 1 ? right[cur] : left[cur];
                    count[cur]--;
                }
            }
        }
        return answers;
    }
}
