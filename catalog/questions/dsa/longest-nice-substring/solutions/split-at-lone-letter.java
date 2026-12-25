import java.util.HashSet;
import java.util.Set;

class Solution {
    public String longestNiceSubstring(String s) {
        Set<Character> letters = new HashSet<>();
        for (char ch : s.toCharArray()) letters.add(ch);
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            char other = Character.isLowerCase(ch) ? Character.toUpperCase(ch) : Character.toLowerCase(ch);
            boolean lone = !letters.contains(other);
            if (lone) {
                // No nice substring can contain this letter, so solve each side on its own.
                String left = longestNiceSubstring(s.substring(0, i));
                String right = longestNiceSubstring(s.substring(i + 1));
                return right.length() > left.length() ? right : left;
            }
        }
        return s;
    }
}
