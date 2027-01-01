class Solution {
    public long[] countPairsByDistance(int n, int x, int y) {
        int a = Math.min(x, y), b = Math.max(x, y);
        long[] answer = new long[n];
        if (a == b) {
            for (int k = 1; k <= n; k++) answer[k - 1] = 2L * (n - k);
            return answer;
        }
        int ring = b - a + 1, left = a - 1, right = n - b;
        int half = ring / 2;
        long[] pairs = new long[n + 4];
        long[] around = new long[half + 1];

        // Two ring houses. Going once round meets each pair from both of its ends.
        for (int gap = 1; gap <= half; gap++) {
            around[gap] = 2 * gap < ring ? 2 : 1;
            long found = ring * around[gap] / 2;
            pairs[gap] += found;
        }

        for (int size : new int[] {left, right}) {
            // The tail's houses with the ring end it hangs from, then with each other.
            for (int d = 1; d <= size; d++) pairs[d] += 1;
            for (int d = 1; d < size; d++) pairs[d] += size - d;
            // The tail's houses with the ring houses t streets round from that end.
            long[] changes = new long[n + 4];
            long[] added = new long[n + 4];
            for (int t = 1; t <= half; t++) {
                int first = t + 1, last = t + size;
                changes[first] += around[t];
                changes[last + 1] -= around[t];
            }
            for (int k = 1; k <= n; k++) {
                added[k] = added[k - 1] + changes[k];
                pairs[k] += added[k];
            }
        }

        // One house in each tail, with the extra street between them.
        long[] jumps = new long[n + 4];
        for (int back = 1; back <= left; back++) {
            int near = back + 1 + 1, far = back + 1 + right;
            jumps[near] += 1;
            jumps[far + 1] -= 1;
        }
        long[] crossing = new long[n + 4];
        for (int k = 1; k <= n; k++) {
            crossing[k] = crossing[k - 1] + jumps[k];
            pairs[k] += crossing[k];
        }

        for (int k = 1; k <= n; k++) answer[k - 1] = 2 * pairs[k];
        return answer;
    }
}
