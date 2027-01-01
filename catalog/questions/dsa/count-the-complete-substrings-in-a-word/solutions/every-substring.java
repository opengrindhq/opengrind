import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countCompleteSubstrings(String word, int k) {
        int n = word.length();
        int total = 0;
        for (int start = 0; start < n; start++) {
            int[] counts = new int[26];
            List<Integer> ends = new ArrayList<>(); // where the complete substrings that begin at start end
            for (int end = start; end < n; end++) {
                if (end > start) {
                    int gap = Math.abs(word.charAt(end) - word.charAt(end - 1));
                    if (gap > 2) {
                        break;
                    }
                }
                counts[word.charAt(end) - 'a']++;
                boolean complete = true;
                for (int v : counts) {
                    if (v != 0 && v != k) {
                        complete = false;
                    }
                }
                if (complete) {
                    ends.add(end);
                }
            }
            total += ends.size();
        }
        return total;
    }
}
