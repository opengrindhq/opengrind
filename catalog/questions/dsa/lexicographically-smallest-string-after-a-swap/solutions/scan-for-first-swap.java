class Solution {
    public String getSmallestString(String s) {
        char[] digits = s.toCharArray();
        for (int i = 0; i + 1 < digits.length; i++) {
            char left = digits[i], right = digits[i + 1];
            boolean sameParity = (left - right) % 2 == 0;
            if (left > right && sameParity) {
                digits[i] = right;
                digits[i + 1] = left;
                break;
            }
        }
        return new String(digits);
    }
}
