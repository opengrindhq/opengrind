class Solution {
    public String smallestNumberWithDigitSum(int n, int k) {
        if (k < 1 || k > 9 * n) return "-1";
        int[] digits = new int[n];
        int most = 9 * (n - 1); // the most the digits after the first can add
        int first = Math.max(1, k - most);
        digits[0] = first;
        int rem = k - first;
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
