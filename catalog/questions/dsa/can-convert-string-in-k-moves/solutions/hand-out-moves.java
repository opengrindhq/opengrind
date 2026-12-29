import java.util.HashSet;
import java.util.Set;

class Solution {
    public boolean canConvertString(String s, String t, int k) {
        if (s.length() != t.length()) return false;
        Set<Integer> used = new HashSet<>();  // the move numbers already handed out
        for (int i = 0; i < s.length(); i++) {
            int d = (t.charAt(i) - s.charAt(i) + 26) % 26;
            if (d == 0) continue;
            int lap = 0;  // how many times we have gone 26 moves further on
            int move = d;
            while (used.contains(move)) {
                lap++;
                move = d + 26 * lap;
            }
            if (move > k) return false;
            used.add(move);
        }
        return true;
    }
}
