import java.util.HashSet;
import java.util.Set;

class Solution {
    public boolean isItPossible(String word1, String word2) {
        for (int i = 0; i < word1.length(); i++) {
            for (int j = 0; j < word2.length(); j++) {
                String swapped1 = word1.substring(0, i) + word2.charAt(j) + word1.substring(i + 1);
                String swapped2 = word2.substring(0, j) + word1.charAt(i) + word2.substring(j + 1);
                int new1 = distinctLetters(swapped1);
                int new2 = distinctLetters(swapped2);
                if (new1 == new2) return true;
            }
        }
        return false;
    }

    private int distinctLetters(String word) {
        Set<Character> letters = new HashSet<>();
        for (char ch : word.toCharArray()) letters.add(ch);
        return letters.size();
    }
}
