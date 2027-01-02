import java.util.ArrayList;
import java.util.List;

class Solution {
    public int minCharacters(String a, String b) {
        int best = a.length() + b.length();
        // Third rule: both strings become the same single letter.
        for (char letter = 'a'; letter <= 'z'; letter++) {
            int changes = 0;
            for (int i = 0; i < a.length(); i++) if (a.charAt(i) != letter) changes++;
            for (int i = 0; i < b.length(); i++) if (b.charAt(i) != letter) changes++;
            best = Math.min(best, changes);
        }
        // First two rules: draw a line after one letter, then read both strings against it.
        for (char letter = 'a'; letter < 'z'; letter++) {
            List<Integer> aboveA = new ArrayList<>(), belowB = new ArrayList<>();
            for (int i = 0; i < a.length(); i++) if (a.charAt(i) > letter) aboveA.add(i);
            for (int i = 0; i < b.length(); i++) if (b.charAt(i) <= letter) belowB.add(i);
            // Each character is on the wrong side for exactly one of the two orders.
            int bFirst = (a.length() - aboveA.size()) + (b.length() - belowB.size());
            int aFirst = aboveA.size() + belowB.size();
            best = Math.min(best, Math.min(aFirst, bFirst));
            // Every character is at or before the line, so later lines cost the same.
            if (aboveA.isEmpty() && belowB.size() == b.length()) break;
        }
        return best;
    }
}
