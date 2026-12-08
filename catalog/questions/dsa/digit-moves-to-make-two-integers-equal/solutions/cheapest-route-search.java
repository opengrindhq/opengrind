class Solution {
    public int minOperations(int n, int m) {
        int digits = String.valueOf(n).length();
        int size = 1;
        for (int i = 0; i < digits; i++) size *= 10;
        boolean[] prime = new boolean[size];
        Arrays.fill(prime, true);
        prime[0] = false;
        prime[1] = false;
        for (int p = 2; p * p < size; p++) {
            if (prime[p]) {
                for (int q = p * p; q < size; q += p) prime[q] = false;
            }
        }
        if (prime[n] || prime[m]) return -1;
        int[] best = new int[size];
        Arrays.fill(best, Integer.MAX_VALUE);
        best[n] = n;
        PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> Integer.compare(a[0], b[0]));
        heap.add(new int[]{n, n});
        while (!heap.isEmpty()) {
            int[] top = heap.poll();
            int cost = top[0];
            int value = top[1];
            if (value == m) return cost;
            if (cost > best[value]) continue;
            int unit = 1;
            for (int place = 0; place < digits; place++) {
                int digit = value / unit % 10;
                for (int step = -1; step <= 1; step += 2) {
                    if (digit + step < 0 || digit + step > 9) continue;
                    int next = value + step * unit;
                    if (prime[next]) continue;
                    if (cost + next < best[next]) {
                        best[next] = cost + next;
                        heap.add(new int[]{cost + next, next});
                    }
                }
                unit *= 10;
            }
        }
        return -1;
    }
}
