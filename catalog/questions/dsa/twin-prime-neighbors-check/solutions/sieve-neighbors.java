class Solution {
    public List<Boolean> primeNeighbors(int[] queries) {
        int max = 0;
        for (int q : queries) max = Math.max(max, q);
        int limit = max + 2;
        boolean[] isPrime = new boolean[limit];
        Arrays.fill(isPrime, true);
        isPrime[0] = isPrime[1] = false;
        for (int i = 2; (long) i * i < limit; i++) {
            if (isPrime[i]) {
                for (int j = i * i; j < limit; j += i) isPrime[j] = false;
            }
        }
        List<Boolean> out = new ArrayList<>();
        for (int n : queries) out.add(isPrime[n - 1] && isPrime[n + 1]);
        return out;
    }
}
