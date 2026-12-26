import java.util.*;
class Solution {
    public boolean equalFrequency(String word) {
        for (int i = 0; i < word.length(); i++) {
            String rest = word.substring(0, i) + word.substring(i + 1);
            Map<Character, Integer> counts = new HashMap<>();
            for (char ch : rest.toCharArray()) counts.merge(ch, 1, Integer::sum);
            if (new HashSet<>(counts.values()).size() == 1) return true;
        }
        return false;
    }
}
