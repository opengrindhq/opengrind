class Solution {
    public int monotoneIncreasingDigits(int n) {
        char[] digits = String.valueOf(n).toCharArray();
        int i = 1;
        while (i < digits.length && digits[i - 1] <= digits[i]) {
            i++;
        }
        if (i < digits.length) {
            // Lower the digit before the first drop, stepping back over earlier digits that now drop too.
            while (i > 0 && digits[i - 1] > digits[i]) {
                digits[i - 1]--;
                i--;
            }
            for (int j = i + 1; j < digits.length; j++) {
                digits[j] = '9';
            }
        }
        int answer = Integer.parseInt(new String(digits));
        return answer;
    }
}
