class Solution {
    private boolean isBetween(char ch, char first, char last) {
        boolean inside = ch >= first && ch <= last;  // both ends belong to the run
        return inside;
    }

    public int classifyCharacterCase(char ch) {
        boolean isUpper = isBetween(ch, 'A', 'Z');
        boolean isLower = isBetween(ch, 'a', 'z');
        if (isUpper) return 1;
        if (isLower) return 0;
        return -1;
    }
}
