class Solution {
    private int k;
    private long[] memo;
    private boolean[] prime;

    // How many ways the last `left` digits can finish a start that has remainder rem and digit sum s.
    private long ways(int left, int rem, int s) {
        if (left == 0) return (rem == 0 && prime[s]) ? 1 : 0;
        int key = (left * k + rem) * 91 + s;  // one number for all three
        if (memo[key] >= 0) return memo[key];
        long count = 0;
        for (int d = 0; d <= 9; d++) count += ways(left - 1, (rem * 10 + d) % k, s + d);
        memo[key] = count;
        return count;
    }

    // Count N from 0 to x. Zero never counts, since its digit sum is 0.
    private long upto(int x) {
        if (x <= 0) return 0;
        String digits = Integer.toString(x);
        int n = digits.length();
        long total = 0;
        int rem = 0, s = 0;
        for (int i = 0; i < n; i++) {
            int c = digits.charAt(i) - '0';
            // A digit below the bound's digit leaves every later digit free.
            for (int d = 0; d < c; d++) {
                int newRem = (rem * 10 + d) % k;
                int newSum = s + d;
                long found = ways(n - i - 1, newRem, newSum);
                total += found;
            }
            // Then keep the bound's own digit and move on.
            rem = (rem * 10 + c) % k;
            s += c;
        }
        int itself = (rem == 0 && prime[s]) ? 1 : 0;
        return total + itself;
    }

    public int countPrimeDigitMultiples(int a, int b, int k) {
        this.k = k;
        prime = new boolean[91];
        for (int p : new int[]{2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71, 73, 79, 83, 89}) prime[p] = true;
        memo = new long[11 * k * 91];
        Arrays.fill(memo, -1);
        long upToB = upto(b);
        long belowA = upto(a - 1);
        return (int) (upToB - belowA);
    }
}
