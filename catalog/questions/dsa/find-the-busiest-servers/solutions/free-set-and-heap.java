class Solution {
    public int[] busiestServers(int k, int[] arrival, int[] load) {
        // Fenwick tree over server numbers 1..k, counting the free servers.
        int[] tree = new int[k + 1];
        for (int i = 1; i <= k; i++) tree[i] = i & -i;
        int freeTotal = k;
        int top = 1;
        while (top * 2 <= k) top *= 2;

        PriorityQueue<long[]> busy = new PriorityQueue<>((a, b) -> Long.compare(a[0], b[0]));
        int[] handled = new int[k];
        for (int i = 0; i < arrival.length; i++) {
            long t = arrival[i];
            while (!busy.isEmpty() && busy.peek()[0] <= t) {
                long[] done = busy.poll();
                update(tree, (int) done[1] + 1, 1);
                freeTotal++;
            }
            if (freeTotal == 0) continue;
            int before = prefix(tree, i % k);
            int server = kthFree(tree, top, freeTotal > before ? before + 1 : 1) - 1;
            update(tree, server + 1, -1);
            freeTotal--;
            busy.add(new long[] {t + load[i], server});
            handled[server]++;
        }

        int best = 0;
        for (int h : handled) best = Math.max(best, h);
        int count = 0;
        for (int h : handled) if (h == best) count++;
        int[] result = new int[count];
        int at = 0;
        for (int s = 0; s < k; s++) if (handled[s] == best) result[at++] = s;
        return result;
    }

    private static void update(int[] tree, int i, int delta) {
        int k = tree.length - 1;
        for (; i <= k; i += i & -i) tree[i] += delta;
    }

    private static int prefix(int[] tree, int i) {
        int total = 0;
        for (; i > 0; i -= i & -i) total += tree[i];
        return total;
    }

    private static int kthFree(int[] tree, int top, int rank) {
        int k = tree.length - 1;
        int pos = 0;
        for (int step = top; step > 0; step >>= 1) {
            if (pos + step <= k && tree[pos + step] < rank) {
                pos += step;
                rank -= tree[pos];
            }
        }
        return pos + 1;
    }
}
