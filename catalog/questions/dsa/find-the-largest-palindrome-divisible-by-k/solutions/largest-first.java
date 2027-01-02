import java.util.Arrays;

class Solution {
    public String largestPalindrome(int n, int k) {
        int half = n / 2;
        // The free digits: the first half, and the middle digit when n is odd.
        int[] digits = new int[n - half];
        Arrays.fill(digits, 9);
        while (digits[0] > 0) { // no leading zero
            StringBuilder number = new StringBuilder();
            for (int d : digits) {
                number.append(d);
            }
            for (int i = half - 1; i >= 0; i--) {
                number.append(digits[i]);
            }
            int rest = 0;
            for (int i = 0; i < n; i++) {
                rest = (rest * 10 + (number.charAt(i) - '0')) % k;
            }
            if (rest == 0) {
                return number.toString();
            }
            // Count the free digits down by one.
            int i = digits.length - 1;
            while (digits[i] == 0) {
                digits[i] = 9;
                i--;
            }
            digits[i]--;
        }
        return "";
    }
}
