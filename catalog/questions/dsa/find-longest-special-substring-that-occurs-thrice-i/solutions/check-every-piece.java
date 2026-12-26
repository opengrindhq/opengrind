import java.util.HashSet;
import java.util.Set;

class Solution {
    public int maximumLength(String s) {
        int n = s.length();
        int best = -1;
        Set<String> counted = new HashSet<>();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j <= n; j++) {
                String piece = s.substring(i, j);
                int size = piece.length();
                if (piece.chars().distinct().count() != 1 || counted.contains(piece)) continue;
                counted.add(piece);
                // Count every place the piece starts, overlaps included: one copy each.
                int copies = 0;
                for (int p = 0; p <= n - size; p++) {
                    if (s.startsWith(piece, p)) copies++;
                }
                if (copies >= 3) best = Math.max(best, size);
            }
        }
        return best;
    }
}
