class Solution {
    public String smallestNumberWithDigitSum(int n, int k) {
        char[] digits = new char[n];
        java.util.Arrays.fill(digits, '0');
        digits[0] = '1';
        while (true) {
            String number = new String(digits);
            int total = 0;
            for (char d : digits) total += d - '0';
            if (total == k) return number;
            // Add one: 9s at the end turn to 0, and the digit before them goes up.
            int i = n - 1;
            while (i >= 0 && digits[i] == '9') {
                digits[i] = '0';
                i--;
            }
            if (i < 0) return "-1";
            digits[i]++;
        }
    }
}
