import java.util.Arrays;

class Solution {
    public int[] smallestPrefixWithKPrimes(int[][] queries) {
        int limit = 1;
        for (int[] q : queries) limit = Math.max(limit, q[1]);
        boolean[] isPrime = new boolean[limit + 1];
        Arrays.fill(isPrime, true);
        isPrime[0] = isPrime[1] = false;
        for (int i = 2; (long) i * i <= limit; i++) {
            if (isPrime[i]) {
                int square = i * i; // smaller multiples of i are already struck out
                for (int j = square; j <= limit; j += i) isPrime[j] = false;
            }
        }
        int[] count = new int[limit + 1]; // count[x] = primes from 1 to x
        for (int x = 1; x <= limit; x++) count[x] = count[x - 1] + (isPrime[x] ? 1 : 0);
        int[] answers = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int a = queries[i][0], b = queries[i][1], k = queries[i][2];
            int before = count[a - 1]; // primes too small for this query
            int target = before + k;
            int reach = count[b];
            if (reach < target) {
                answers[i] = -1;
                continue;
            }
            int lo = 0, hi = count.length;
            while (lo < hi) { // find the first x with count[x] >= target
                int mid = (lo + hi) >>> 1;
                int midCount = count[mid];
                if (midCount < target) lo = mid + 1;
                else hi = mid;
            }
            answers[i] = lo;
        }
        return answers;
    }
}
