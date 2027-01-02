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
        int placed = 0;
        boolean changed = false;
        for (int i = 0; i < n && placed < m; i++) {
            char need = word2.charAt(placed);
            // rest: the latest index where the letters after word2[placed] can start.
            int rest = latest[placed + 1];
            if (word1.charAt(i) == need) {
                seq[count++] = i;
                placed++;
            } else if (!changed && rest > i) {
                seq[count++] = i;
                placed++;
                changed = true;
            }
        }
        return placed == m ? seq : new int[0];
    }
}
