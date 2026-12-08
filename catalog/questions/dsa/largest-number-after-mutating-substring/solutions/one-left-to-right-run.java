class Solution {
    public String maximumNumber(String num, int[] change) {
        char[] digits = num.toCharArray();
        int n = digits.length;
        int start = 0;
        while (start < n && change[digits[start] - '0'] <= digits[start] - '0') {
            start++;
        }
        // Map from the first improvement while the table keeps each digit the same or larger.
        for (int i = start; i < n; i++) {
            int d = digits[i] - '0';
            if (change[d] < d) {
                break;
            }
            digits[i] = (char) ('0' + change[d]);
        }
        return new String(digits);
    }
}
