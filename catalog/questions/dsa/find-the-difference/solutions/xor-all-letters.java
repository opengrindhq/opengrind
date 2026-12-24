class Solution {
    public char findTheDifference(String s, String t) {
        // Two copies of a letter flip the same bits twice, so only the added letter's code is left.
        int result = 0;
        for (int i = 0; i < s.length(); i++) {
            int code = s.charAt(i);
            result ^= code;
        }
        for (int i = 0; i < t.length(); i++) {
            int code = t.charAt(i);
            result ^= code;
        }
        return (char) result;
    }
}
