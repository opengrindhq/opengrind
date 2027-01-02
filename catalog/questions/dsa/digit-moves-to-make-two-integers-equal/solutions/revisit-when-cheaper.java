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
        int[] best = new int[size]; // the least total found so far for each value
        Arrays.fill(best, Integer.MAX_VALUE);
        best[n] = n;
        Deque<Integer> queue = new ArrayDeque<>(); // values whose neighbours still need a look, in order
        queue.add(n);
        while (!queue.isEmpty()) {
            int value = queue.poll();
            int unit = 1;
            for (int place = 0; place < digits; place++) {
                int digit = value / unit % 10;
                for (int step = 1; step >= -1; step -= 2) {
                    if (digit + step < 0 || digit + step > 9) continue;
                    int next = value + step * unit;
                    if (prime[next]) continue;
                    int total = best[value] + next;
                    // A total no lower than the target's can't lead to a cheaper route.
                    if (total < best[next] && total < best[m]) {
                        best[next] = total;
                        if (next != m) queue.add(next);
                    }
                }
                unit *= 10;
            }
        }
        return best[m] == Integer.MAX_VALUE ? -1 : best[m];
    }
}
