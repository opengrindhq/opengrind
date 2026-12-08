class Solution {
    public int distinctEchoSubstrings(String text) {
        final long M1 = 67108859L, M2 = 33554393L, B = 131L;
        int n = text.length();
        long[] h1 = new long[n + 1], h2 = new long[n + 1], p1 = new long[n + 1], p2 = new long[n + 1];
        p1[0] = 1;
        p2[0] = 1;
        for (int k = 0; k < n; k++) {
            long code = text.charAt(k);
            h1[k + 1] = (h1[k] * B + code) % M1;
            h2[k + 1] = (h2[k] * B + code) % M2;
            p1[k + 1] = p1[k] * B % M1;
            p2[k + 1] = p2[k] * B % M2;
        }
        HashSet<Long> seen = new HashSet<>();
        for (int half = 1; half <= n / 2; half++) {
            int run = 0;
            for (int j = 0; j + half < n; j++) {
                if (text.charAt(j) == text.charAt(j + half)) {
                    run++;
                    if (run >= half) {
                        int start = j - half + 1, end = start + 2 * half;
                        long a = ((h1[end] - h1[start] * p1[2 * half]) % M1 + M1) % M1;
                        long b = ((h2[end] - h2[start] * p2[2 * half]) % M2 + M2) % M2;
                        seen.add(a * M2 + b);
                    }
                } else {
                    run = 0;
                }
            }
        }
        return seen.size();
    }
}
