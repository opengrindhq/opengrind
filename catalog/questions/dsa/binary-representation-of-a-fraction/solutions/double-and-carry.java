class Solution {
    public String binaryFraction(double n) {
        if (n == 0) return "0";
        StringBuilder bits = new StringBuilder();
        while (n > 0 && bits.length() < 30) {
            char digit;
            double doubled = n * 2;
            if (doubled >= 1) {
                digit = '1';
                n = doubled - 1;
            } else {
                digit = '0';
                n = doubled;
            }
            bits.append(digit);
        }
        if (n > 0) return "ERROR";
        return "0." + bits;
    }
}
