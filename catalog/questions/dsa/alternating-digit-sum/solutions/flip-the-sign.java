class Solution {
    public int alternateDigitSum(int n) {
        int total = 0;
        int sign = 1;
        for (char c : Integer.toString(n).toCharArray()) {
            total += sign * (c - '0');
            sign = -sign;
        }
        return total;
    }
}
