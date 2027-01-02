class Solution {
    public String maximumNumber(String num, int[] change) {
        char[] digits = num.toCharArray();
        int n = digits.length;
        int start = 0;
        while (start < n && change[digits[start] - '0'] <= digits[start] - '0') {
            start++;
        }
        // Map from start on, and stop before the first digit that would drop.
        for (int i = start; i < n; i++) {
            int d = digits[i] - '0';
            int mapped = change[d];
            if (mapped < d) {
                break;
            }
            digits[i] = (char) ('0' + mapped);
        }
        return new String(digits);
    }
}
