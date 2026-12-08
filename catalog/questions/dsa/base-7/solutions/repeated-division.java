class Solution {
    public String convertToBase7(int num) {
        if (num == 0) return "0";
        boolean negative = num < 0;
        long n = Math.abs((long) num);
        StringBuilder digits = new StringBuilder();
        while (n > 0) {
            digits.append(n % 7);
            n /= 7;
        }
        if (negative) digits.append('-');
        return digits.reverse().toString();
    }
}
