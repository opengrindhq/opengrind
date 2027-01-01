class Solution {
    public String baseNeg2(int n) {
        if (n == 0) return "0";
        StringBuilder digits = new StringBuilder();
        while (n != 0) {
            int bit = n & 1;
            digits.append(bit);
            int rest = n - bit;
            n = rest / -2;
        }
        return digits.reverse().toString();
    }
}
