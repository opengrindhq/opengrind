class Solution {
    public int longestPath(int[] parent, String s) {
        int n = parent.length;
        List<List<Integer>> children = new ArrayList<>();
        for (int v = 0; v < n; v++) children.add(new ArrayList<>());
        for (int v = 1; v < n; v++) children.get(parent[v]).add(v);

        // Breadth-first order from the root, so every node comes before its children.
        int[] order = new int[n];
        int head = 0, tail = 0;
        order[tail++] = 0;
        while (head < tail) {
            int v = order[head++];
            for (int c : children.get(v)) order[tail++] = c;
        }

        int[] down = new int[n];  // the longest valid chain that starts at v and goes down
        Arrays.fill(down, 1);
        int best = 1;
        for (int i = n - 1; i >= 0; i--) {
            int v = order[i];
            int first = 0, second = 0;  // the two longest valid chains hanging below v
            for (int c : children.get(v)) {
                if (s.charAt(c) != s.charAt(v)) {
                    if (down[c] > first) {
                        second = first;
                        first = down[c];
                    } else if (down[c] > second) {
                        second = down[c];
                    }
                }
            }
            int chain = first + 1;             // one side can carry on up to the parent
            int through = first + second + 1;  // both sides, with v as the highest node
            down[v] = chain;
            best = Math.max(best, through);
        }
        return best;
    }
}
