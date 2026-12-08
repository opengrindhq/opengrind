class Solution {
    public boolean isSortable(String s) {
        int n = s.length();
        // cleanLeft[p]: the first p characters have no two side-by-side zeros.
        boolean[] cleanLeft = new boolean[n + 1];
        boolean[] cleanRight = new boolean[n + 1];
        Arrays.fill(cleanLeft, true);
        Arrays.fill(cleanRight, true);
        for (int p = 2; p <= n; p++) {
            cleanLeft[p] = cleanLeft[p - 1] && !(s.charAt(p - 2) == '0' && s.charAt(p - 1) == '0');
        }
        // cleanRight[p]: the characters from index p on have no two side-by-side ones.
        for (int p = n - 2; p >= 0; p--) {
            cleanRight[p] = cleanRight[p + 1] && !(s.charAt(p) == '1' && s.charAt(p + 1) == '1');
        }
        for (int p = 0; p <= n; p++) {
            if (p > 0 && p < n && s.charAt(p - 1) == '0' && s.charAt(p) == '1') continue;
            if (cleanLeft[p] && cleanRight[p]) return true;
        }
        return false;
    }
}
