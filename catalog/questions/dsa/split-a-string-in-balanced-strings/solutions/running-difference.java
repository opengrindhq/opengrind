class Solution {
    public int balancedStringSplit(String s) {
        int pieces = 0, difference = 0;
        for (char ch : s.toCharArray()) {
            difference += ch == 'L' ? 1 : -1;
            if (difference == 0) pieces++;
        }
        return pieces;
    }
}
