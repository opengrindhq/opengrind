class Solution {
    public int[] numbersWithThreeDivisors(int n) {
        // The largest number whose square still fits in n.
        int limit = 0;
        while ((limit + 1) * (limit + 1) <= n) limit++;
        boolean[] isPrime = new boolean[limit + 1];
        Arrays.fill(isPrime, true);
        List<Integer> result = new ArrayList<>();
        for (int p = 2; p <= limit; p++) {
            if (!isPrime[p]) continue;
            int square = p * p;
            result.add(square);
            // Smaller multiples of p have a smaller prime factor, so they are struck out already.
            for (int j = square; j <= limit; j += p) isPrime[j] = false;
        }
        int[] out = new int[result.size()];
        for (int i = 0; i < out.length; i++) out[i] = result.get(i);
        return out;
    }
}
