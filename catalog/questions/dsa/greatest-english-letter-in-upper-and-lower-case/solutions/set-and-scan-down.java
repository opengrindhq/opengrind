class Solution {
    public String greatestLetter(String s) {
        boolean[] seen = new boolean[128];
        for (int i = 0; i < s.length(); i++) {
            seen[s.charAt(i)] = true;
        }
        for (char upper = 'Z'; upper >= 'A'; upper--) {
            if (seen[upper] && seen[Character.toLowerCase(upper)]) {
                return String.valueOf(upper);
            }
        }
        return "";
    }
}
