class Solution {
    public int[] smallestPrefixWithKPrimes(int[][] queries) {
        int[] answers = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int a = queries[i][0], b = queries[i][1], k = queries[i][2];
            int answer = -1;
            int found = 0;
            for (int x = a; x <= b; x++) {
                int divisor = smallestDivisor(x); // x itself when nothing smaller divides it
                if (x > 1 && divisor == x) found++;
                if (found == k) {
                    answer = x;
                    break;
                }
            }
            answers[i] = answer;
        }
        return answers;
    }

    private int smallestDivisor(int x) {
        for (int d = 2; d * d <= x; d++)
            if (x % d == 0) return d;
        return x;
    }
}
