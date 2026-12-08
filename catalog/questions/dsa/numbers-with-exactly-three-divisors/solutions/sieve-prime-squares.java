class Solution {
    public int[] numbersWithThreeDivisors(int n) {
        int limit = 0;
        while ((limit + 1) * (limit + 1) <= n) limit++;
        boolean[] isPrime = new boolean[limit + 1];
        Arrays.fill(isPrime, true);
        List<Integer> result = new ArrayList<>();
        for (int p = 2; p <= limit; p++) {
            if (!isPrime[p]) continue;
            result.add(p * p);
            for (long j = (long) p * p; j <= limit; j += p) isPrime[(int) j] = false;
        }
        int[] out = new int[result.size()];
        for (int i = 0; i < out.length; i++) out[i] = result.get(i);
        return out;
    }
}
