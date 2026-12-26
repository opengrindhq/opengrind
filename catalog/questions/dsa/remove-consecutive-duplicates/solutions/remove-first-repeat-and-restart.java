class Solution {
    public String removeConsecutiveDuplicates(String s) {
        for (int i = 1; i < s.length(); i++) {
            if (s.charAt(i) == s.charAt(i - 1)) {
                // Search the shorter string again until no repeat is left.
                return removeConsecutiveDuplicates(s.substring(0, i) + s.substring(i + 1));
            }
        }
        return s;
    }
}
