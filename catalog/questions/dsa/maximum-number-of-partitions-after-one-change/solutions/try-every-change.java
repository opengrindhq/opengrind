class Solution {
    private int countPieces(char[] s, int k) {
        int n = s.length, pieces = 0, i = 0;
        while (i < n) {
            pieces++;
            int seen = 0, size = 0; // the letters of this piece, one bit each, and how many
            while (i < n && ((seen >> (s[i] - 'a') & 1) == 1 || size < k)) {
                if ((seen >> (s[i] - 'a') & 1) == 0) size++;
                seen |= 1 << (s[i] - 'a');
                i++;
            }
        }
        return pieces;
    }

    public int maxPartitionsAfterOperations(String s, int k) {
        char[] letters = s.toCharArray();
        int best = countPieces(letters, k);
        for (int p = 0; p < letters.length; p++) {
            char kept = letters[p];
            for (char c = 'a'; c <= 'z'; c++) {
                if (c == kept) continue;
                letters[p] = c;
                best = Math.max(best, countPieces(letters, k));
            }
            letters[p] = kept;
        }
        return best;
    }
}
