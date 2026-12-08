class Solution {
    public int firstRepeatedDigit(String digits) {
        boolean[] seen = new boolean[10];
        for (int i = 0; i < digits.length(); i++) {
            int d = digits.charAt(i) - '0';
            if (seen[d]) return d;
            seen[d] = true;
        }
        return -1;
    }
}
