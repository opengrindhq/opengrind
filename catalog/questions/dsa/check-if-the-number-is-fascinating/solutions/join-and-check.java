class Solution {
    public boolean isFascinating(int n) {
        String joined = "" + n + (2 * n) + (3 * n);
        if (joined.length() != 9 || joined.indexOf('0') >= 0) {
            return false;
        }
        Set<Character> digits = new HashSet<>();
        for (char c : joined.toCharArray()) {
            digits.add(c);
        }
        return digits.size() == 9;
    }
}
