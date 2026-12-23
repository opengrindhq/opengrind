class Solution {
    public int[] busiestServers(int k, int[] arrival, int[] load) {
        long[] freeAt = new long[k]; // the moment each server is free again
        int[] handled = new int[k];
        for (int i = 0; i < arrival.length; i++) {
            int start = i % k;
            int server = -1; // nobody has taken it yet
            for (int step = 0; step < k; step++) {
                int candidate = (start + step) % k;
                if (freeAt[candidate] <= arrival[i]) {
                    server = candidate;
                    break;
                }
            }
            if (server == -1) continue; // every server is busy: dropped
            long finish = (long) arrival[i] + load[i];
            freeAt[server] = finish;
            handled[server]++;
        }
        int best = 0;
        for (int h : handled) best = Math.max(best, h);
        int count = 0;
        for (int h : handled) if (h == best) count++;
        int[] busiest = new int[count];
        int at = 0;
        for (int s = 0; s < k; s++) if (handled[s] == best) busiest[at++] = s;
        return busiest;
    }
}
