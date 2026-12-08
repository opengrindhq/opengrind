class Solution {
    public int fewestBalancedPieces(String s) {
        int n = s.length();
        int[] best = new int[n + 1];
        Arrays.fill(best, n);
        best[0] = 0;
        for (int start = 0; start < n; start++) {
            int[] counts = new int[26];
            int distinct = 0;
            int most = 0;
            for (int end = start; end < n; end++) {
                int letter = s.charAt(end) - 'a';
                if (counts[letter] == 0) distinct++;
                counts[letter]++;
                most = Math.max(most, counts[letter]);
                if (distinct * most == end - start + 1) {
                    best[end + 1] = Math.min(best[end + 1], best[start] + 1);
                }
            }
        }
        return best[n];
    }
}
