class Solution {
    public int maximumInvitations(int[] favorite) {
        int n = favorite.length;
        int[] indeg = new int[n];
        int[] depth = new int[n];
        for (int f : favorite) indeg[f]++;

        ArrayDeque<Integer> queue = new ArrayDeque<>();
        for (int i = 0; i < n; i++)
            if (indeg[i] == 0) queue.add(i);
        while (!queue.isEmpty()) {
            int u = queue.poll();
            int v = favorite[u];
            depth[v] = Math.max(depth[v], depth[u] + 1);
            if (--indeg[v] == 0) queue.add(v);
        }

        boolean[] visited = new boolean[n];
        int bestRing = 0, pairTotal = 0;
        for (int i = 0; i < n; i++) {
            if (indeg[i] == 0 || visited[i]) continue;
            List<Integer> ring = new ArrayList<>();
            int j = i;
            while (!visited[j]) {
                visited[j] = true;
                ring.add(j);
                j = favorite[j];
            }
            if (ring.size() == 2) pairTotal += 2 + depth[ring.get(0)] + depth[ring.get(1)];
            else bestRing = Math.max(bestRing, ring.size());
        }
        return Math.max(bestRing, pairTotal);
    }
}
