class Solution {
    public boolean isFascinating(int n) {
        String joined = "";
        for (int times = 1; times <= 3; times++) {
            int multiple = times * n;
            joined += multiple;
        }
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
