class Solution {
    private int k;
    private long[] memo;
    private boolean[] prime;

    private long ways(int left, int rem, int s) {
        if (left == 0) return (rem == 0 && prime[s]) ? 1 : 0;
        int idx = (left * k + rem) * 91 + s;
        if (memo[idx] >= 0) return memo[idx];
        long total = 0;
        for (int d = 0; d <= 9; d++) total += ways(left - 1, (rem * 10 + d) % k, s + d);
        memo[idx] = total;
        return total;
    }

    private long upto(int x) {
        String digits = Integer.toString(x);
        int n = digits.length();
        long total = 0;
        int rem = 0, s = 0;
        for (int i = 0; i < n; i++) {
            int c = digits.charAt(i) - '0';
            for (int d = 0; d < c; d++) total += ways(n - i - 1, (rem * 10 + d) % k, s + d);
            rem = (rem * 10 + c) % k;
            s += c;
        }
        if (rem == 0 && prime[s]) total++;
        return total;
    }

    public int countPrimeDigitMultiples(int a, int b, int k) {
        this.k = k;
        prime = new boolean[91];
        for (int p : new int[]{2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71, 73, 79, 83, 89}) prime[p] = true;
        memo = new long[11 * k * 91];
        Arrays.fill(memo, -1);
        return (int) (upto(b) - upto(a - 1));
    }
}
