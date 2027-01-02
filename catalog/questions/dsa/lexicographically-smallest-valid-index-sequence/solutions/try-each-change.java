class Solution {
    public int[] smallestValidIndices(String word1, String word2) {
        int n = word1.length(), m = word2.length();
        int[] best = new int[0];
        for (int free = 0; free < m; free++) {
            // word2[free] may take any letter; every other letter must match exactly.
            int[] picks = new int[m];
            int j = 0;
            for (int i = 0; i < n; i++) {
                if (j < m && (j == free || word1.charAt(i) == word2.charAt(j))) picks[j++] = i;
            }
            if (j == m && (best.length == 0 || smaller(picks, best))) best = picks;
        }
        return best;
    }

    private boolean smaller(int[] a, int[] b) {
        for (int k = 0; k < a.length; k++) {
            if (a[k] != b[k]) return a[k] < b[k];
        }
        return false;
    }
}
