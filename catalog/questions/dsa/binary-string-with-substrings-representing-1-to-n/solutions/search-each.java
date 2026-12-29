class Solution {
    public boolean queryString(String s, int n) {
        for (int value = 1; value <= n; value++) {
            String piece = Integer.toBinaryString(value);  // the spelling, with no leading zeros
            int at = s.indexOf(piece);
            if (at < 0) return false;
        }
        return true;
    }
}
