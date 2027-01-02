class Solution {
    public int largestCyclicComponent(int n, int[] sources, int[] targets) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < n; i++) adj.add(new ArrayList<>());
        boolean[] selfLoop = new boolean[n];
        for (int e = 0; e < sources.length; e++) {
            adj.get(sources[e]).add(targets[e]);
            if (sources[e] == targets[e]) selfLoop[sources[e]] = true;
        }
        int[] index = new int[n];
        Arrays.fill(index, -1);
        int[] low = new int[n];
        boolean[] onStack = new boolean[n];
        int[] stk = new int[n];
        int top = 0;
        int[] workV = new int[n];
        int[] workPos = new int[n];
        int wtop = 0;
        int counter = 0, best = 0;
        int written;  // the last low written on reaching a node or using an edge back
        for (int start = 0; start < n; start++) {
            if (index[start] != -1) continue;
            stk[top++] = start;
            onStack[start] = true;
            workV[wtop] = start;
            workPos[wtop] = 0;
            wtop++;
            index[start] = low[start] = written = counter++;
            while (wtop > 0) {
                int v = workV[wtop - 1];
                int pos = workPos[wtop - 1];
                if (pos < adj.get(v).size()) {
                    workPos[wtop - 1]++;
                    int w = adj.get(v).get(pos);
                    if (index[w] == -1) {
                        stk[top++] = w;
                        onStack[w] = true;
                        workV[wtop] = w;
                        workPos[wtop] = 0;
                        wtop++;
                        index[w] = low[w] = written = counter++;
                    } else if (onStack[w]) {
                        low[v] = written = Math.min(low[v], index[w]);
                    }
                } else {
                    wtop--;
                    if (wtop > 0) {
                        int u = workV[wtop - 1];
                        low[u] = Math.min(low[u], low[v]);
                    }
                    if (low[v] == index[v]) {
                        int size = 0, x;
                        do {
                            x = stk[--top];
                            onStack[x] = false;
                            size++;
                        } while (x != v);
                        boolean cyclic = size > 1 || selfLoop[v];
                        if (cyclic && size > best) best = size;
                    }
                }
            }
        }
        return best;
    }
}
