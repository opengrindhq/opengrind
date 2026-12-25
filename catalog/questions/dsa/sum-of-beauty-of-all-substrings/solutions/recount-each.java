import java.util.HashMap;
import java.util.Map;

class Solution {
    public int beautySum(String s) {
        int n = s.length();
        int total = 0;
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                Map<Character, Integer> counts = new HashMap<>();
                for (int i = start; i <= end; i++) {
                    counts.merge(s.charAt(i), 1, Integer::sum);
                }
                int most = 0, least = Integer.MAX_VALUE;
                for (int count : counts.values()) {
                    most = Math.max(most, count);
                    least = Math.min(least, count);
                }
                int beauty = most - least;
                total += beauty;
            }
        }
        return total;
    }
}
