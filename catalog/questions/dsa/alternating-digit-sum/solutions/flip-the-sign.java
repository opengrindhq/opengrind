class Solution {
    public int alternateDigitSum(int n) {
        int total = 0;
        int sign = 1;
        for (char digit : Integer.toString(n).toCharArray()) {
            int term = sign * (digit - '0');
            total += term;
            sign = -sign;
        }
        return total;
    }
}
