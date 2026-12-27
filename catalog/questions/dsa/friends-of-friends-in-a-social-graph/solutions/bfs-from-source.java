class Solution {
    public int[] friendsOfFriends(int users, int[] left, int[] right, int source) {
        List<List<Integer>> adj = new ArrayList<>();
        for (int i = 0; i < users; i++) adj.add(new ArrayList<>());
        for (int i = 0; i < left.length; i++) {
            adj.get(left[i]).add(right[i]);
            adj.get(right[i]).add(left[i]);
        }
        int[] dist = new int[users];
        Arrays.fill(dist, -1);
        dist[source] = 0;
        Deque<Integer> queue = new ArrayDeque<>();
        queue.add(source);
        while (!queue.isEmpty()) {
            int u = queue.poll();
            for (int v : adj.get(u)) {
                if (dist[v] == -1) {
                    dist[v] = dist[u] + 1;
                    queue.add(v);
                }
            }
        }
        int count = 0;
        for (int d : dist) if (d == 2) count++;
        int[] result = new int[count];
        int k = 0;
        for (int user = 0; user < users; user++) {
            if (dist[user] == 2) result[k++] = user;
        }
        return result;
    }
}
