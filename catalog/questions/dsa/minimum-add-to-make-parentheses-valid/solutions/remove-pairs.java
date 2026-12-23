class Solution {
    public int minAddToMakeValid(String s) {
        // Each "()" pair needs no insertion, so drop pairs until none are left.
        while (s.contains("()")) {
            s = s.replace("()", "");
        }
        return s.length();
    }
}
