class Solution {
    public int countNiceSequences(int[] arr) {
        final long MOD = 1000000007L;
        int n = arr.length;
        boolean[] composite = new boolean[n + 1];
        List<Integer> primes = new ArrayList<>();
        for (int i = 2; i <= n; i++) {
            if (composite[i]) continue;
            primes.add(i);
            for (int j = i * i; j <= n; j += i) composite[j] = true;
        }
        Map<Integer, Integer> required = new HashMap<>();
        for (int m = 1; m <= n; m++) {
            int x = arr[m - 1];
            if (x == -1) continue;
            if (x < 0 || x >= m) return 0;
            for (int p : primes) {
                if (p > m) break;
                long pj = p;
                for (int j = 1; m % pj == 0; j++) {
                    int r = (int) (x % pj);
                    int key = p * 100 + j;
                    Integer old = required.get(key);
                    if (old != null && old != r) return 0;
                    required.put(key, r);
                    pj *= p;
                }
            }
        }
        long result = 1;
        for (int p : primes) {
            long[] chain = {1};
            int prev = 1;
            int pj = p;
            for (int j = 1; pj <= n; j++) {
                Integer fixed = required.get(p * 100 + j);
                long[] cur = new long[pj];
                for (int w = 0; w < pj; w++) {
                    if (fixed == null || w == fixed) cur[w] = chain[w % prev];
                }
                chain = cur;
                prev = pj;
                pj *= p;
            }
            long total = 0;
            for (long v : chain) total += v;
            result = result * (total % MOD) % MOD;
        }
        return (int) result;
    }
}
