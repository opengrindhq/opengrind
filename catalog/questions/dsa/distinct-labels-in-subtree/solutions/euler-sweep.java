class Solution {
    public int[] distinctInSubtrees(int[] parent, int[] labels, int[] queries) {
        int n = parent.length;
        List<List<Integer>> children = new ArrayList<>();
        for (int i = 0; i < n; i++) children.add(new ArrayList<>());
        for (int v = 1; v < n; v++) children.get(parent[v]).add(v);
        int[] tin = new int[n];
        int[] tout = new int[n];
        int[] order = new int[n];
        int m = 0;
        Deque<int[]> todo = new ArrayDeque<>();
        todo.push(new int[]{0, 0});
        while (!todo.isEmpty()) {
            int[] top = todo.pop();
            int v = top[0];
            if (top[1] == 1) {
                tout[v] = m - 1;
                continue;
            }
            tin[v] = m;
            order[m++] = v;
            todo.push(new int[]{v, 1});
            for (int c : children.get(v)) todo.push(new int[]{c, 0});
        }
        int q = queries.length;
        Integer[] byEnd = new Integer[q];
        for (int i = 0; i < q; i++) byEnd[i] = i;
        Arrays.sort(byEnd, (a, b) -> tout[queries[a]] - tout[queries[b]]);
        int[] tree = new int[m + 1];
        Map<Integer, Integer> last = new HashMap<>();
        int[] answers = new int[q];
        int qi = 0;
        for (int pos = 0; pos < m; pos++) {
            int c = labels[order[pos]];
            if (last.containsKey(c)) add(tree, last.get(c), -1);
            add(tree, pos, 1);
            last.put(c, pos);
            while (qi < q && tout[queries[byEnd[qi]]] == pos) {
                int idx = byEnd[qi];
                answers[idx] = prefix(tree, pos) - prefix(tree, tin[queries[idx]] - 1);
                qi++;
            }
        }
        return answers;
    }

    static void add(int[] tree, int i, int d) {
        for (i++; i < tree.length; i += i & -i) tree[i] += d;
    }

    static int prefix(int[] tree, int i) {
        int s = 0;
        for (i++; i > 0; i -= i & -i) s += tree[i];
        return s;
    }
}
