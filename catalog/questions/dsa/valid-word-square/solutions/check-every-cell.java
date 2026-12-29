class Solution {
    public boolean validWordSquare(String[] words) {
        int n = words.length;
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < words[i].length(); j++) {
                char letter = words[i].charAt(j);
                // The partner is letter i of word j. That word may be missing, or too short.
                if (j >= n || i >= words[j].length()) return false;
                char partner = words[j].charAt(i);
                if (partner != letter) return false;
            }
        }
        return true;
    }
}
