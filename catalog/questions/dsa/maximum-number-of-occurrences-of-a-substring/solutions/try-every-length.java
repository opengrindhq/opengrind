class Solution {
    public int maxFreq(String s, int maxLetters, int minSize, int maxSize) {
        int best = 0;
        // Every allowed length gets its own full pass over the string.
        for (int size = minSize; size <= maxSize; size++) {
            Map<String, Integer> counts = new HashMap<>();
            for (int start = 0; start + size <= s.length(); start++) {
                String piece = s.substring(start, start + size);
                boolean[] seen = new boolean[26];
                int distinct = 0;
                for (int k = 0; k < piece.length(); k++) {
                    int letter = piece.charAt(k) - 'a';
                    if (!seen[letter]) {
                        seen[letter] = true;
                        distinct++;
                    }
                }
                if (distinct <= maxLetters) {
                    int count = counts.merge(piece, 1, Integer::sum);
                    best = Math.max(best, count);
                }
            }
        }
        return best;
    }
}
