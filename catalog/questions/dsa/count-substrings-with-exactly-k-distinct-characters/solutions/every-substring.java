import java.util.HashSet;
import java.util.Set;

class Solution {
    public long countKDistinct(String s, int k) {
        long total = 0;
        for (int start = 0; start < s.length(); start++) {
            Set<Character> seen = new HashSet<>();
            int found = 0;  // substrings from this start with exactly k different letters
            for (int end = start; end < s.length(); end++) {
                seen.add(s.charAt(end));
                if (seen.size() > k) break;  // every longer one holds these letters too
                if (seen.size() == k) found++;
            }
            total += found;
        }
        return total;
    }
}
