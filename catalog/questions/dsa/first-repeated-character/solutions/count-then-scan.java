class Solution {
    public char firstRepeated(String s) {
        int[] counts = new int[26];
        for (int i = 0; i < s.length(); i++) {
            counts[s.charAt(i) - 'a']++;
        }
        for (int i = 0; i < s.length(); i++) {
            if (counts[s.charAt(i) - 'a'] >= 2) {
                return s.charAt(i);
            }
        }
        return '%';
    }
}
