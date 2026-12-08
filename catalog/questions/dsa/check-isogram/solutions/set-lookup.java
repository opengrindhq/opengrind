class Solution {
    public boolean isIsogram(String text) {
        boolean[] seen = new boolean[26];
        for (char c : text.toLowerCase().toCharArray()) {
            if (c < 'a' || c > 'z') continue;
            if (seen[c - 'a']) return false;
            seen[c - 'a'] = true;
        }
        return true;
    }
}
