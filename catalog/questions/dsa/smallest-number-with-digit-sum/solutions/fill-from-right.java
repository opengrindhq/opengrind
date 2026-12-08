class Solution {
    public String smallestNumberWithDigitSum(int n, int k) {
        if (k < 1 || k > 9 * n) return "-1";
        int[] digits = new int[n];
        digits[0] = Math.max(1, k - 9 * (n - 1));
        int rem = k - digits[0];
        for (int i = n - 1; i > 0; i--) {
            int d = Math.min(9, rem);
            digits[i] = d;
            rem -= d;
        }
        StringBuilder sb = new StringBuilder();
        for (int d : digits) sb.append(d);
        return sb.toString();
    }
}
