class Solution {
    public int numberOfSpecialChars(String word) {
        StringBuilder special = new StringBuilder();
        for (int i = 0; i < word.length(); i++) {
            char c = word.charAt(i);
            char capital = Character.toUpperCase(c);
            // Start only from a lowercase letter that isn't counted yet.
            if (c == capital || special.indexOf(String.valueOf(c)) >= 0) continue;
            for (int j = 0; j < word.length(); j++) {
                char other = word.charAt(j);
                if (other == capital) {
                    special.append(c);
                    break;
                }
            }
        }
        return special.length();
    }
}
