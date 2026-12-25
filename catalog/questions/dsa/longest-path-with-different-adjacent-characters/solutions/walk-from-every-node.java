class Solution {
    public int longestPath(int[] parent, String s) {
        int n = parent.length;
        List<List<Integer>> adj = new ArrayList<>();
        for (int v = 0; v < n; v++) adj.add(new ArrayList<>());
        for (int v = 1; v < n; v++) {
            adj.get(v).add(parent[v]);
            adj.get(parent[v]).add(v);
        }

        int best = 1;
        for (int start = 0; start < n; start++) {
            // Walk outwards from this start without turning back, keeping every step valid.
            Map<Integer, Integer> count = new HashMap<>();  // how many nodes the walk from start to each reached node holds
            int longest = 1;  // the longest valid walk from this start
            Deque<int[]> stack = new ArrayDeque<>();
            stack.push(new int[] {start, -1, 1});
            while (!stack.isEmpty()) {
                int[] top = stack.pop();
                int v = top[0], prev = top[1], length = top[2];
                count.put(v, length);
                longest = Math.max(longest, length);
                for (int w : adj.get(v)) {
                    if (w != prev && s.charAt(w) != s.charAt(v)) stack.push(new int[] {w, v, length + 1});
                }
            }
            best = Math.max(best, longest);
        }
        return best;
    }
}
