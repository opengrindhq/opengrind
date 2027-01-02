import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class Solution {
    public char dominantGrade(String grades) {
        List<Character> high = new ArrayList<>();
        List<Character> low = new ArrayList<>();
        for (int i = 0; i < grades.length(); i++) {
            char g = grades.charAt(i);
            if (g <= 'C') {
                high.add(g);
            } else {
                low.add(g);
            }
        }
        if (high.size() > low.size()) return Collections.min(high);
        if (low.size() > high.size()) return Collections.min(low);
        // On a tie both piles hold something, so compare the best of each.
        char bestHigh = Collections.min(high);
        char bestLow = Collections.min(low);
        return bestHigh < bestLow ? bestHigh : bestLow;
    }
}
