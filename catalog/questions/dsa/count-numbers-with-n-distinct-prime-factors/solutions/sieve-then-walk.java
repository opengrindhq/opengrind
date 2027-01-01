class Solution {
    public int[] countWithPrimeFactors(int[] lows, int[] highs, int[] counts) {
        int limit = 0;
        for (int high : highs) limit = Math.max(limit, high);
        int[] distinct = new int[limit + 1];
        for (int p = 2; p <= limit; p++) {
            int hits = distinct[p];  // how many smaller primes divide p
            if (hits == 0) {
                for (int m = p; m <= limit; m += p) distinct[m]++;
            }
        }
        int[] answer = new int[lows.length];
        for (int i = 0; i < lows.length; i++) {
            int matches = 0;
            for (int x = lows[i]; x <= highs[i]; x++) {
                if (distinct[x] == counts[i]) matches++;
            }
            answer[i] = matches;
        }
        return answer;
    }
}
