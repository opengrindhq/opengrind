class Solution {
    public List<List<Integer>> findPrimePairs(int n) {
        // isPrime[k] stays true until a smaller prime that divides k strikes it out.
        boolean[] isPrime = new boolean[n + 1];
        Arrays.fill(isPrime, true);
        isPrime[0] = isPrime[1] = false;
        for (int p = 2; p * p <= n; p++) {
            if (isPrime[p]) {
                // A multiple between p and p * p has a smaller prime factor, so it is already gone.
                int square = p * p;
                for (int multiple = square; multiple <= n; multiple += p) isPrime[multiple] = false;
            }
        }

        // Past half of n, the same pairs come back with x and y swapped.
        List<List<Integer>> pairs = new ArrayList<>();
        for (int x = 2; x <= n / 2; x++) {
            int y = n - x;
            if (isPrime[x] && isPrime[y]) pairs.add(List.of(x, y));
        }
        return pairs;
    }
}
