class Solution {
    public int heightAfterDeletions(int[] parent, int[] deleted) {
        int n = parent.length;
        boolean[] gone = new boolean[n];
        for (int d : deleted) gone[d] = true;
        int best = 0;
        for (int v = 0; v < n; v++) {
            if (gone[v]) continue;
            int count = 0, u = v;
            while (u != -1) {
                if (!gone[u]) count++;
                u = parent[u];
            }
            best = Math.max(best, count);
        }
        return best;
    }
}
