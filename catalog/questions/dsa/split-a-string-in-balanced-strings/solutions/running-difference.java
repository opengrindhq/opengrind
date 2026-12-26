class Solution {
    public int balancedStringSplit(String s) {
        int pieces = 0, difference = 0;
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            difference += ch == 'L' ? 1 : -1;
            if (difference == 0) pieces++;
        }
        return pieces;
    }
}
