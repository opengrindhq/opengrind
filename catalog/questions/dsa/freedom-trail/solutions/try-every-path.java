import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

class Solution {
    private String key;
    private int r;
    private Map<Character, List<Integer>> copies;

    public int findRotateSteps(String ring, String key) {
        this.key = key;
        r = ring.length();
        copies = new HashMap<>();
        for (int i = 0; i < r; i++) {
            copies.computeIfAbsent(ring.charAt(i), c -> new ArrayList<>()).add(i);
        }
        int fewest = spell(0, 0);
        return fewest;
    }

    // Fewest steps to spell the word from letter i on when dial position at is under the pointer.
    private int spell(int i, int at) {
        if (i == key.length()) return 0;
        char letter = key.charAt(i);
        int best = Integer.MAX_VALUE;
        for (int to : copies.get(letter)) {
            int gap = Math.abs(at - to);
            int turns = Math.min(gap, r - gap); // the shorter way round
            int after = spell(i + 1, to);
            int total = turns + 1 + after;
            best = Math.min(best, total);
        }
        return best;
    }
}
