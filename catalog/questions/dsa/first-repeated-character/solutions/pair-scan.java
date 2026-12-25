class Solution {
    public char firstRepeated(String s) {
        for (int i = 0; i < s.length(); i++) {
            String rest = s.substring(i + 1);
            if (rest.indexOf(s.charAt(i)) >= 0) {
                return s.charAt(i);
            }
        }
        return '%';
    }
}
