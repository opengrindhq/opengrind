import java.util.*;

class Solution {
    public String longestDupSubstring(String s) {
        int n = s.length();
        for (int length = n - 1; length > 0; length--) {
            Set<String> seen = new HashSet<>();
            for (int start = 0; start <= n - length; start++) {
                String piece = s.substring(start, start + length);
                if (seen.contains(piece)) return piece;
                seen.add(piece);
            }
        }
        return "";
    }
}
