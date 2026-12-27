class Solution {
    public int smallestSourceVertex(int n, int[][] edges) {
        List<List<Integer>> out = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            out.add(new ArrayList<>());
        }
        for (int[] e : edges) {
            out.get(e[0]).add(e[1]);
        }
        for (int start = 0; start < n; start++) {
            boolean[] seen = new boolean[n];
            seen[start] = true;
            Deque<Integer> todo = new ArrayDeque<>();
            todo.push(start);
            int count = 1;
            while (!todo.isEmpty()) {
                int u = todo.pop();
                for (int w : out.get(u)) {
                    if (!seen[w]) {
                        seen[w] = true;
                        count++;
                        todo.push(w);
                    }
                }
            }
            if (count == n) return start;
        }
        return -1;
    }
}
