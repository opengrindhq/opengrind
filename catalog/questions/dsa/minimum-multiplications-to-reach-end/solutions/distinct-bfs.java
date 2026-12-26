class Solution {
    public int minMultiplications(int[] arr, int start, int end) {
        if (start == end) return 0;
        Set<Integer> multipliers = new HashSet<>();
        for (int a : arr) multipliers.add(a);
        int[] dist = new int[100000];
        Arrays.fill(dist, -1);
        dist[start] = 0;
        ArrayDeque<Integer> queue = new ArrayDeque<>();
        queue.add(start);
        while (!queue.isEmpty()) {
            int value = queue.poll();
            for (int m : multipliers) {
                int nxt = (int) ((long) value * m % 100000);
                if (dist[nxt] == -1) {
                    dist[nxt] = dist[value] + 1;
                    if (nxt == end) return dist[nxt];
                    queue.add(nxt);
                }
            }
        }
        return -1;
    }
}
