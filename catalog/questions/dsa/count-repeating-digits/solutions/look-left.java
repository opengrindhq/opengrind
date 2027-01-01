class Solution {
    public int countRepeatingDigits(int n) {
        String digits = String.valueOf(n);
        int repeats = 0;
        for (int i = 0; i < digits.length(); i++) {
            char digit = digits.charAt(i);
            for (int j = 0; j < i; j++) {
                if (digits.charAt(j) == digit) {
                    repeats++;
                    break;
                }
            }
        }
        return repeats;
    }
}
