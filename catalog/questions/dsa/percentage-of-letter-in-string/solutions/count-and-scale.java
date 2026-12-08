class Solution {
    public int percentageLetter(String s, char letter) {
        int matches = 0;
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == letter) matches++;
        }
        return matches * 100 / s.length();
    }
}
