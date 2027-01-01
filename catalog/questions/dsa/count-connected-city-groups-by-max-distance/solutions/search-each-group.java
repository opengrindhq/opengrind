class Solution {
    private Map<Integer, Integer> distancesInside(int start, int mask, int[][] edges) {
        // Walk outward from start along roads whose both ends are in the group.
        Map<Integer, Integer> dist = new HashMap<>();
        dist.put(start, 0);
        ArrayDeque<Integer> queue = new ArrayDeque<>();
        queue.add(start);
        while (!queue.isEmpty()) {
            int x = queue.poll();
            for (int[] e : edges) {
                if (e[0] != x && e[1] != x) continue;
                int y = e[0] == x ? e[1] : e[0];
                if (((mask >> (y - 1)) & 1) == 1 && !dist.containsKey(y)) {
                    dist.put(y, dist.get(x) + 1);
                    queue.add(y);
                }
            }
        }
        return dist;
    }

    public int[] countConnectedGroups(int n, int[][] edges) {
        int[] answer = new int[n - 1];
        for (int mask = 1; mask < (1 << n); mask++) {
            // Bit city - 1 of mask is set when the city is in the group.
            List<Integer> group = new ArrayList<>();
            for (int city = 1; city <= n; city++) {
                if (((mask >> (city - 1)) & 1) == 1) group.add(city);
            }
            int size = group.size();
            if (size < 2) continue;
            int spread = 0;
            int reached = 0;
            for (int start : group) {
                Map<Integer, Integer> dist = distancesInside(start, mask, edges);
                reached = dist.size();
                if (reached < size) break;
                for (int d : dist.values()) spread = Math.max(spread, d);
            }
            // A walk that misses a city means the group is not connected.
            if (reached == size) answer[spread - 1]++;
        }
        return answer;
    }
}
