class Solution {
    public int percentageLetter(String s, char letter) {
        int matches = 0;
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            if (ch == letter) matches++;
        }
        int scaled = matches * 100;
        int percentage = scaled / s.length();
        return percentage;
    }
}
