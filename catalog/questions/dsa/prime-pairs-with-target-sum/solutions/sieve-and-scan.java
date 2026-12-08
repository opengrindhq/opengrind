class Solution {
    public List<List<Integer>> findPrimePairs(int n) {
        boolean[] isPrime = new boolean[n + 1];
        Arrays.fill(isPrime, true);
        for (long p = 2; p * p <= n; p++) {
            if (isPrime[(int) p]) {
                for (long m = p * p; m <= n; m += p) isPrime[(int) m] = false;
            }
        }
        List<List<Integer>> pairs = new ArrayList<>();
        for (int x = 2; x <= n / 2; x++) {
            if (isPrime[x] && isPrime[n - x]) pairs.add(List.of(x, n - x));
        }
        return pairs;
    }
}
