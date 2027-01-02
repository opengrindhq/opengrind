class Solution {
    public int minValidStrings(String[] words, String target) {
        long P1 = 1000000007L, P2 = 998244353L, B1 = 131L, B2 = 137L;
        int n = target.length();
        // Hashes of every prefix of the target, under two moduli, and the powers of the base.
        long[] h1 = new long[n + 1], h2 = new long[n + 1];
        long[] pw1 = new long[n + 1], pw2 = new long[n + 1];
        pw1[0] = 1;
        pw2[0] = 1;
        for (int i = 0; i < n; i++) {
            long code = target.charAt(i);
            h1[i + 1] = (h1[i] * B1 + code) % P1;
            h2[i + 1] = (h2[i] * B2 + code) % P2;
            pw1[i + 1] = pw1[i] * B1 % P1;
            pw2[i + 1] = pw2[i] * B2 % P2;
        }
        // The hash of every prefix of every word, joined into one number per prefix.
        HashSet<Long> known = new HashSet<>();
        int longest = 0;
        for (String word : words) {
            longest = Math.max(longest, word.length());
            long a = 0, b = 0;
            for (int t = 0; t < word.length(); t++) {
                long code = word.charAt(t);
                a = (a * B1 + code) % P1;
                b = (b * B2 + code) % P2;
                known.add(a * P2 + b);
            }
        }
        // reach[i]: the longest valid piece that starts at position i. Shorter pieces from i are valid too.
        int[] reach = new int[n];
        for (int i = 0; i < n; i++) {
            int lo = 0, hi = Math.min(longest, n - i);
            while (lo < hi) {
                int mid = (lo + hi + 1) / 2;
                int stop = i + mid;  // where a piece of mid letters ends
                long a = ((h1[stop] - h1[i] * pw1[mid]) % P1 + P1) % P1;
                long b = ((h2[stop] - h2[i] * pw2[mid]) % P2 + P2) % P2;
                if (known.contains(a * P2 + b)) {
                    lo = mid;
                } else {
                    hi = mid - 1;
                }
            }
            reach[i] = lo;
        }
        // best[j]: fewest pieces that spell target[:j], or -1.
        int[] best = new int[n + 1];
        Arrays.fill(best, -1);
        best[0] = 0;
        PriorityQueue<int[]> heap = new PriorityQueue<>((x, y) -> x[0] - y[0]);
        for (int j = 1; j <= n; j++) {
            int i = j - 1;
            int end = i + reach[i];
            if (best[i] >= 0 && reach[i] > 0) heap.add(new int[] {best[i], end});
            while (!heap.isEmpty() && heap.peek()[1] < j) heap.poll();
            if (!heap.isEmpty()) best[j] = heap.peek()[0] + 1;
        }
        return best[n];
    }
}
