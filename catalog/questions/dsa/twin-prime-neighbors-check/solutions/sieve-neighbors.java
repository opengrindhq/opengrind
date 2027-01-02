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
                // A multiple between i and i * i has a smaller prime factor, so it is already struck out.
                int square = i * i;
                for (int j = square; j < limit; j += i) isPrime[j] = false;
            }
        }
        List<Boolean> out = new ArrayList<>();
        for (int n : queries) {
            int below = n - 1, above = n + 1;
            out.add(isPrime[below] && isPrime[above]);
        }
        return out;
    }
}
