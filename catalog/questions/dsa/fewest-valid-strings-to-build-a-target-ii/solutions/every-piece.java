import java.util.Arrays;

class Solution {
    public int minValidStrings(String[] words, String target) {
        int n = target.length();
        // best[j]: fewest pieces that spell the first j letters of the target, or -1.
        int[] best = new int[n + 1];
        Arrays.fill(best, -1);
        best[0] = 0;
        for (int i = 0; i < n; i++) {
            int reach = 0;  // the longest valid piece that starts at position i
            if (best[i] >= 0) {
                for (String word : words) {
                    int size = 0;
                    while (size < word.length() && i + size < n && word.charAt(size) == target.charAt(i + size)) size++;
                    reach = Math.max(reach, size);
                }
            }
            int end = i + reach;
            int count = best[i] + 1;
            // Every shorter piece from i is valid too, so a piece can end at any of these positions.
            for (int j = i + 1; j <= end; j++) {
                if (best[j] < 0 || count < best[j]) best[j] = count;
            }
        }
        return best[n];
    }
}
