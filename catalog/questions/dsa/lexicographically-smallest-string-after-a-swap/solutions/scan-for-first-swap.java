class Solution {
    public String getSmallestString(String s) {
        char[] digits = s.toCharArray();
        for (int i = 0; i + 1 < digits.length; i++) {
            boolean sameParity = (digits[i] - digits[i + 1]) % 2 == 0;
            if (digits[i] > digits[i + 1] && sameParity) {
                char saved = digits[i];
                digits[i] = digits[i + 1];
                digits[i + 1] = saved;
                break;
            }
        }
        return new String(digits);
    }
}
