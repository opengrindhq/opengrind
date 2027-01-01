class Solution {
    private static final long MOD = 1_000_000_007L;

    public int countGoodIntegers(String num1, String num2, int minSum, int maxSum) {
        int top = Math.max(num1.length(), num2.length());
        int maxDigitSum = 9 * top;
        long[][] ways = new long[top + 1][maxDigitSum + 1];
        ways[0][0] = 1;
        for (int k = 1; k <= top; k++)
            for (int s = 0; s <= maxDigitSum; s++)
                for (int d = 0; d <= 9 && d <= s; d++)
                    ways[k][s] = (ways[k][s] + ways[k - 1][s - d]) % MOD;

        long upToHigh = countUpTo(num2, minSum, maxSum, maxDigitSum, ways);
        long upToLow = countUpTo(num1, minSum, maxSum, maxDigitSum, ways);
        int digitSum1 = 0;
        for (char c : num1.toCharArray()) digitSum1 += c - '0';
        long lowItself = digitSum1 >= minSum && digitSum1 <= maxSum ? 1 : 0;
        long answer = (upToHigh - upToLow + lowItself) % MOD;
        if (answer < 0) answer += MOD;
        return (int) answer;
    }

    private long countUpTo(String x, int minSum, int maxSum, int maxDigitSum, long[][] ways) {
        long total = 0;
        int prefix = 0, length = x.length();
        for (int i = 0; i < length; i++) {
            int digit = x.charAt(i) - '0';
            int rest = length - i - 1;
            for (int d = 0; d < digit; d++) {
                int base = prefix + d;
                int lo = Math.max(0, minSum - base);
                int hi = Math.min(maxSum - base, maxDigitSum);
                long found = 0;
                for (int t = lo; t <= hi; t++) found = (found + ways[rest][t]) % MOD;
                total = (total + found) % MOD;
            }
            prefix += digit;
        }
        long found = prefix >= minSum && prefix <= maxSum ? 1 : 0;
        return (total + found) % MOD;
    }
}
