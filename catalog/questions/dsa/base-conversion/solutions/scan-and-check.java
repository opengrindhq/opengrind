class Solution {
    public int toDecimal(String digits, int base) {
        long value = 0;
        for (int i = 0; i < digits.length(); i++) {
            char ch = digits.charAt(i);
            int d = (ch >= 'A') ? ch - 'A' + 10 : ch - '0';
            if (d >= base) return -1;
            value = value * base + d;
        }
        return (int) value;
    }
}
