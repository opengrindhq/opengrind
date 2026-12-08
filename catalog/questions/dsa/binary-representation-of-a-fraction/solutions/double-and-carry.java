class Solution {
    public String binaryFraction(double n) {
        if (n == 0) return "0";
        StringBuilder bits = new StringBuilder();
        while (n > 0 && bits.length() < 30) {
            n *= 2;
            if (n >= 1) {
                bits.append('1');
                n -= 1;
            } else {
                bits.append('0');
            }
        }
        if (n > 0) return "ERROR";
        return "0." + bits;
    }
}
