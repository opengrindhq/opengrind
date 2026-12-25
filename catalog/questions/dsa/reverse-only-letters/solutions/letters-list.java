import java.util.ArrayList;
import java.util.List;

class Solution {
    public String reverseOnlyLetters(String s) {
        List<Character> letters = new ArrayList<>();
        for (char c : s.toCharArray()) {
            if (Character.isLetter(c)) letters.add(c);
        }
        StringBuilder out = new StringBuilder();
        for (char c : s.toCharArray()) {
            if (Character.isLetter(c)) {
                char taken = letters.remove(letters.size() - 1);  // the last letter not used yet
                out.append(taken);
            } else {
                out.append(c);
            }
        }
        return out.toString();
    }
}
