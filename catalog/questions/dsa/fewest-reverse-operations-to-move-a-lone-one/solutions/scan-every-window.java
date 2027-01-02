class Solution {
    public int[] minReverseOperations(int n, int p, int[] banned, int k) {
        boolean[] blocked = new boolean[n];
        for (int c : banned) blocked[c] = true;
        int[] dist = new int[n];
        Arrays.fill(dist, -1);
        dist[p] = 0;
        int[] queue = new int[n];
        int head = 0, tail = 0;
        queue[tail++] = p;
        while (head < tail) {
            int q = queue[head++];
            int moves = dist[q] + 1;
            // Blocks of k cells that hold q start at every s in this range.
            for (int s = Math.max(0, q - k + 1); s <= Math.min(q, n - k); s++) {
                int end = s + k - 1;
                int t = s + end - q;  // where the 1 lands: as far from the block's end as q is from its start
                if (!blocked[t] && dist[t] == -1) {
                    dist[t] = moves;
                    queue[tail++] = t;
                }
            }
        }
        return dist;
    }
}
