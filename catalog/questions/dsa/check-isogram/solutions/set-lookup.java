class Solution {
    public boolean isIsogram(String text) {
        boolean[] seen = new boolean[26];
        for (int i = 0; i < text.length(); i++) {
            char low = Character.toLowerCase(text.charAt(i));
            if (low < 'a' || low > 'z') continue;
            if (seen[low - 'a']) return false;
            seen[low - 'a'] = true;
        }
        return true;
    }
}
