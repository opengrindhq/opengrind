import java.util.HashSet;
import java.util.Set;

class Solution {
    public int maxProduct(String[] words) {
        int best = 0;
        int n = words.length;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                Set<Character> left = lettersOf(words[i]);
                Set<Character> right = lettersOf(words[j]);
                Set<Character> shared = new HashSet<>(left);
                shared.retainAll(right);
                if (shared.isEmpty()) {
                    int score = words[i].length() * words[j].length();
                    best = Math.max(best, score);
                }
            }
        }
        return best;
    }

    private Set<Character> lettersOf(String word) {
        Set<Character> letters = new HashSet<>();
        for (int k = 0; k < word.length(); k++) {
            letters.add(word.charAt(k));
        }
        return letters;
    }
}
