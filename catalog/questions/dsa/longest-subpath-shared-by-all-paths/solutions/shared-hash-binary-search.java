class Solution {
    public int longestCommonSubpath(int n, int[][] paths) {
        final long M1 = 67108859L, M2 = 33554393L, B1 = 131L, B2 = 137L;
        int k = paths.length;
        int shortest = Integer.MAX_VALUE;
        for (int[] p : paths) shortest = Math.min(shortest, p.length);
        long[] pow1 = new long[shortest + 1], pow2 = new long[shortest + 1];
        pow1[0] = 1;
        pow2[0] = 1;
        for (int i = 1; i <= shortest; i++) {
            pow1[i] = pow1[i - 1] * B1 % M1;
            pow2[i] = pow2[i - 1] * B2 % M2;
        }
        long[][] h1 = new long[k][], h2 = new long[k][];
        for (int r = 0; r < k; r++) {
            h1[r] = new long[paths[r].length + 1];
            h2[r] = new long[paths[r].length + 1];
            for (int i = 0; i < paths[r].length; i++) {
                h1[r][i + 1] = (h1[r][i] * B1 + paths[r][i] + 1) % M1;
                h2[r][i + 1] = (h2[r][i] * B2 + paths[r][i] + 1) % M2;
            }
        }
        int lo = 0, hi = shortest;
        while (lo < hi) {
            int mid = (lo + hi + 1) / 2;
            HashSet<Long> common = null;
            for (int r = 0; r < k; r++) {
                HashSet<Long> keys = new HashSet<>();
                for (int s = 0; s + mid <= paths[r].length; s++) {
                    int end = s + mid;
                    long a = ((h1[r][end] - h1[r][s] * pow1[mid]) % M1 + M1) % M1;
                    long b = ((h2[r][end] - h2[r][s] * pow2[mid]) % M2 + M2) % M2;
                    long key = a * M2 + b;
                    keys.add(key);
                }
                if (common == null) common = keys;
                else common.retainAll(keys);
                if (common.isEmpty()) break;
            }
            if (common != null && !common.isEmpty()) lo = mid;
            else hi = mid - 1;
        }
        return lo;
    }
}
