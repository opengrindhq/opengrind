class Solution {
    public int classifyCharacterCase(char ch) {
        for (int i = 0; i < 26; i++) {
            char upper = (char) ('A' + i);
            char lower = (char) ('a' + i);
            if (ch == upper) return 1;
            if (ch == lower) return 0;
        }
        return -1;
    }
}
