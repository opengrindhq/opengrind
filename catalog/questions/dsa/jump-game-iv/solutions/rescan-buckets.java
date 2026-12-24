class Solution {
    public int minJumps(int[] arr) {
        int n = arr.length;
        Map<Integer, List<Integer>> byValue = new HashMap<>();
        for (int at = 0; at < n; at++) {
            byValue.computeIfAbsent(arr[at], k -> new ArrayList<>()).add(at);
        }
        int[] dist = new int[n]; // fewest jumps to each index; -1 means not reached yet
        Arrays.fill(dist, -1);
        dist[0] = 0;
        Deque<Integer> queue = new ArrayDeque<>();
        queue.add(0);
        while (!queue.isEmpty()) {
            int i = queue.poll();
            List<Integer> group = byValue.get(arr[i]);
            if (i == n - 1) return dist[i];
            int[] neighbours = {i - 1, i + 1};
            for (int j : neighbours) {
                if (j >= 0 && j < n && dist[j] < 0) {
                    dist[j] = dist[i] + 1;
                    queue.add(j);
                }
            }
            // Every index reads its whole group again, even the members already reached.
            for (int j : group) {
                if (dist[j] < 0) {
                    dist[j] = dist[i] + 1;
                    queue.add(j);
                }
            }
        }
        return -1;
    }
}
