class Solution {
    public int countSegments(String s) {
        int count = 0;
        boolean previousIsSpace = true;  // as if a space stood before the string
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            if (ch != ' ' && previousIsSpace) {
                count++;
            }
            previousIsSpace = ch == ' ';
        }
        return count;
    }
}
