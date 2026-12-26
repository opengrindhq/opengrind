import java.util.HashSet;
import java.util.Set;

class Solution {
    public int longestRepeatingSubstring(String s) {
        int n = s.length();
        for (int length = n - 1; length > 0; length--) {
            Set<String> seen = new HashSet<>();
            for (int start = 0; start <= n - length; start++) {
                String piece = s.substring(start, start + length);
                if (seen.contains(piece)) return length;
                seen.add(piece);
            }
        }
        return 0;
    }
}
