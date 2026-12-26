class Solution {
    public boolean isSortable(String s) {
        int n = s.length();
        // cleanLeft[p]: no two 0s left of cut p are neighbours.
        boolean[] cleanLeft = new boolean[n + 1];
        boolean[] cleanRight = new boolean[n + 1];
        Arrays.fill(cleanLeft, true);
        Arrays.fill(cleanRight, true);
        for (int p = 2; p <= n; p++) {
            cleanLeft[p] = cleanLeft[p - 1] && !(s.charAt(p - 2) == '0' && s.charAt(p - 1) == '0');
        }
        // cleanRight[p]: no two 1s right of cut p are neighbours.
        for (int p = n - 2; p >= 0; p--) {
            cleanRight[p] = cleanRight[p + 1] && !(s.charAt(p) == '1' && s.charAt(p + 1) == '1');
        }
        for (int p = 0; p <= n; p++) {
            boolean zeroThenOne = p > 0 && p < n && s.charAt(p - 1) == '0' && s.charAt(p) == '1';
            if (zeroThenOne) continue;
            if (cleanLeft[p] && cleanRight[p]) return true;
        }
        return false;
    }
}
