import java.util.HashMap;
import java.util.HashSet;
import java.util.Map;
import java.util.Set;

class Solution {
    public int findLongestUncommon(String[] strs) {
        // Count, for every distinct string, how many entries can make it.
        Map<String, Integer> owners = new HashMap<>();
        for (String s : strs) {
            Set<String> found = new HashSet<>();
            for (int mask = 0; mask < (1 << s.length()); mask++) {
                StringBuilder made = new StringBuilder();
                for (int i = 0; i < s.length(); i++) {
                    if ((mask >> i & 1) == 1) {
                        made.append(s.charAt(i));
                    }
                }
                found.add(made.toString());
            }
            for (String t : found) {
                owners.merge(t, 1, Integer::sum);
            }
        }
        int best = -1;
        for (Map.Entry<String, Integer> entry : owners.entrySet()) {
            if (entry.getValue() == 1) {
                best = Math.max(best, entry.getKey().length());
            }
        }
        return best;
    }
}
