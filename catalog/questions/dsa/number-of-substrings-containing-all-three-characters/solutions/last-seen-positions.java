class Solution {
    public int numberOfSubstrings(String s) {
        int[] last = {-1, -1, -1};
        long total = 0;
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            last[ch - 'a'] = i;
            int earliest = Math.min(last[0], Math.min(last[1], last[2]));
            if (earliest >= 0) {
                int starts = earliest + 1;
                total += starts;
            }
        }
        return (int) total;
    }
}
