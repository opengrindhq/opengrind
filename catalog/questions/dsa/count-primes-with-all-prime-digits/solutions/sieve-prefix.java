class Solution {
    public int[] countMegaprimes(int[][] queries) {
        int limit = 8000;
        boolean[] isPrime = new boolean[limit + 1];
        Arrays.fill(isPrime, true);
        isPrime[0] = false;
        isPrime[1] = false;
        for (int p = 2; p * p <= limit; p++) {
            if (isPrime[p]) {
                for (int m = p * p; m <= limit; m += p) isPrime[m] = false;
            }
        }
        int[] prefix = new int[limit + 1];
        for (int n = 1; n <= limit; n++) {
            boolean good = isPrime[n];
            for (int x = n; x > 0 && good; x /= 10) {
                int d = x % 10;
                if (d != 2 && d != 3 && d != 5 && d != 7) good = false;
            }
            prefix[n] = prefix[n - 1] + (good ? 1 : 0);
        }
        int[] answer = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            answer[i] = prefix[queries[i][1]] - prefix[queries[i][0] - 1];
        }
        return answer;
    }
}
