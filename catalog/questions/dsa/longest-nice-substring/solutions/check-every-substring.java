import java.util.HashSet;
import java.util.Set;

class Solution {
    public String longestNiceSubstring(String s) {
        String best = "";
        for (int i = 0; i < s.length(); i++) {
            for (int j = i + 1; j <= s.length(); j++) {
                String part = s.substring(i, j);
                Set<Character> letters = new HashSet<>();
                for (char ch : part.toCharArray()) letters.add(ch);
                if (part.length() > best.length() && isNice(part, letters)) {
                    best = part;
                }
            }
        }
        return best;
    }

    private boolean isNice(String part, Set<Character> letters) {
        for (char ch : part.toCharArray()) {
            char other = Character.isLowerCase(ch) ? Character.toUpperCase(ch) : Character.toLowerCase(ch);
            if (!letters.contains(other)) return false;
        }
        return true;
    }
}
