class Solution {
    public int maxActiveSectionsAfterTrade(String s) {
        int n = s.length();
        int best = countOnes(s.toCharArray());
        for (int start = 0, end; start < n; start = end) {
            end = start;
            while (end < n && s.charAt(end) == s.charAt(start)) end++;
            // Only a run of 1s with a 0 on both sides can be turned off.
            if (s.charAt(start) == '0' || start == 0 || end == n) continue;
            char[] on = s.toCharArray();
            Arrays.fill(on, start, end, '0');
            // The longest run of 0s is the best one to fill.
            int gapStart = 0, gapEnd = 0;
            for (int i = 0, j; i < n; i = j) {
                j = i;
                while (j < n && on[j] == on[i]) j++;
                if (on[i] == '0' && j - i > gapEnd - gapStart) {
                    gapStart = i;
                    gapEnd = j;
                }
            }
            Arrays.fill(on, gapStart, gapEnd, '1');
            best = Math.max(best, countOnes(on));
        }
        return best;
    }

    private int countOnes(char[] cells) {
        int count = 0;
        for (char c : cells) if (c == '1') count++;
        return count;
    }
}
