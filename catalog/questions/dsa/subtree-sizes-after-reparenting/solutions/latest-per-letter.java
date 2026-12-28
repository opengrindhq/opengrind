class Solution {
    public int[] findSubtreeSizes(int[] parent, String s) {
        int n = parent.length;
        List<List<Integer>> children = new ArrayList<>();
        for (int i = 0; i < n; i++) children.add(new ArrayList<>());
        for (int i = 1; i < n; i++) children.get(parent[i]).add(i);

        // latest[c] is the deepest node on the current path whose letter is c, or -1.
        int[] latest = new int[26];
        Arrays.fill(latest, -1);
        int[] saved = new int[n], newParent = new int[n], order = new int[n];
        Arrays.fill(saved, -1);
        Arrays.fill(newParent, -1);
        int count = 0;
        Deque<Integer> stack = new ArrayDeque<>();
        stack.push(0);
        while (!stack.isEmpty()) {
            int v = stack.pop();
            if (v < 0) {
                int node = ~v;
                int c = s.charAt(node) - 'a';
                int nearest = saved[node];
                latest[c] = nearest;  // put back what this node replaced
                continue;
            }
            int c = s.charAt(v) - 'a';
            int nearest = latest[c];
            newParent[v] = nearest != -1 ? nearest : parent[v];
            order[count++] = v;
            saved[v] = nearest;
            latest[c] = v;
            stack.push(~v);
            for (int w : children.get(v)) stack.push(w);
        }

        int[] size = new int[n];
        Arrays.fill(size, 1);
        for (int k = n - 1; k >= 0; k--) {
            int u = order[k];
            int above = newParent[u];
            if (above != -1) size[above] += size[u];
        }
        return size;
    }
}
