class Solution {
    public int toDecimal(String digits, int base) {
        long total = 0;
        for (int i = 0; i < digits.length(); i++) {
            char ch = digits.charAt(i);
            int value = (ch >= 'A') ? ch - 'A' + 10 : ch - '0';
            if (value >= base) return -1;
            long shifted = total * base;
            total = shifted + value;
        }
        return (int) total;
    }
}
