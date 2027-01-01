class Solution {
    public boolean isFascinating(int n) {
        int doubled = 2 * n;
        int tripled = 3 * n;
        String joined = "" + n + doubled + tripled;
        if (joined.length() != 9) {
            return false;
        }
        Set<Character> seen = new HashSet<>();
        for (char digit : joined.toCharArray()) {
            if (digit == '0' || seen.contains(digit)) {
                return false;
            }
            seen.add(digit);
        }
        return true;
    }
}
