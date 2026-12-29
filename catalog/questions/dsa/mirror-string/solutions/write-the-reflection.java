class Solution {
    public boolean isMirror(String s) {
        String mirror = "AHIMOTUVWXY"; // the letters that look the same in a mirror
        StringBuilder reflection = new StringBuilder();
        for (int i = s.length() - 1; i >= 0; i--) {
            char letter = s.charAt(i);
            if (mirror.indexOf(letter) < 0) return false;
            reflection.append(letter); // its mirror image is the same letter
        }
        return reflection.toString().equals(s);
    }
}
