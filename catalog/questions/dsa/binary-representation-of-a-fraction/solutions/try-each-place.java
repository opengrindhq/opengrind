class Solution {
    public String binaryFraction(double n) {
        if (n == 0) return "0";
        StringBuilder bits = new StringBuilder();
        double place = 0.5;  // what the first digit after the point is worth
        while (n > 0 && bits.length() < 30) {
            char digit;
            if (n >= place) {
                digit = '1';
                n -= place;
            } else {
                digit = '0';
            }
            bits.append(digit);
            place /= 2;
        }
        if (n > 0) return "ERROR";
        return "0." + bits;
    }
}
