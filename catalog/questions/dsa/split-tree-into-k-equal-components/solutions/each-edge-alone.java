class Solution {
    public boolean canSplitEqual(List<List<Integer>> adj, int k) {
        int n = adj.size();
        if (n % k != 0) return false;
        int need = n / k;
        int cuts = 0;
        for (int a = 0; a < n; a++) {
            for (int b : adj.get(a)) {
                if (a > b) continue; // each edge once
                // Count the nodes on b's side of the edge, never stepping back over it.
                int count = 0;
                Deque<int[]> todo = new ArrayDeque<>();
                todo.push(new int[] {b, a});
                while (!todo.isEmpty()) {
                    int[] top = todo.pop();
                    int u = top[0], came = top[1];
                    count++;
                    for (int v : adj.get(u)) {
                        if (v != came) todo.push(new int[] {v, u});
                    }
                }
                int rest = count % need;
                if (rest == 0) cuts++;
            }
        }
        return cuts == k - 1;
    }
}
