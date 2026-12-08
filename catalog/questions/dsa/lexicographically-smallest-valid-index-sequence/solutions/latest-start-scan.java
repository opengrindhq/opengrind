class Solution {
    public int[] smallestValidIndices(String word1, String word2) {
        int n = word1.length(), m = word2.length();
        int[] latest = new int[m + 1];
        Arrays.fill(latest, -1);
        latest[m] = n;
        int pos = n;
        for (int j = m - 1; j >= 0; j--) {
            pos--;
            while (pos >= 0 && word1.charAt(pos) != word2.charAt(j)) pos--;
            if (pos < 0) break;
            latest[j] = pos;
        }
        int[] seq = new int[m];
        int count = 0;
        int j = 0;
        boolean changed = false;
        for (int i = 0; i < n && j < m; i++) {
            if (word1.charAt(i) == word2.charAt(j)) {
                seq[count++] = i;
                j++;
            } else if (!changed && latest[j + 1] > i) {
                seq[count++] = i;
                j++;
                changed = true;
            }
        }
        return j == m ? seq : new int[0];
    }
}
