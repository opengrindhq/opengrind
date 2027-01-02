class Solution {
    public int firstRepeatedDigit(String digits) {
        for (int i = 0; i < digits.length(); i++) {
            for (int j = 0; j < i; j++) {
                if (digits.charAt(j) == digits.charAt(i)) return digits.charAt(i) - '0';
            }
        }
        return -1;
    }
}
