class Solution {
    public String convertToBase7(int num) {
        if (num == 0) return "0";
        boolean negative = num < 0;
        long n = Math.abs((long) num);
        StringBuilder digits = new StringBuilder();
        while (n > 0) {
            long digit = n % 7;  // left over once the full packs of 7 are made
            digits.append(digit);
            n /= 7;  // the full packs, to be packed in their turn
        }
        if (negative) digits.append('-');
        return digits.reverse().toString();
    }
}
