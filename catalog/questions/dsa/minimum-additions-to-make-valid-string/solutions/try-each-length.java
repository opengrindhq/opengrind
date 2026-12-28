import java.util.ArrayList;
import java.util.List;

class Solution {
    public int addMinimum(String word) {
        for (int blocks = 1; ; blocks++) {
            String text = "abc".repeat(blocks);
            List<Integer> spots = new ArrayList<>();  // where each letter of the word lands in text
            for (int i = 0; i < text.length(); i++) {
                if (spots.size() < word.length() && text.charAt(i) == word.charAt(spots.size())) {
                    spots.add(i);
                }
            }
            if (spots.size() == word.length()) {
                int added = text.length() - word.length();
                return added;
            }
        }
    }
}
