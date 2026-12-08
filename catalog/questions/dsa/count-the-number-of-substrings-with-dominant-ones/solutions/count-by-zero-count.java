class Solution {
    public int numberOfSubstrings(String s) {
        int n = s.length();
        long[] zerosAt = new long[n + 1];
        int m = 0;
        for (int i = 0; i < n; i++) {
            if (s.charAt(i) == '0') zerosAt[m++] = i;
        }
        zerosAt[m] = n;  // sentinel, so the zero after the last one is always there
        long total = 0;
        int zerosBefore = 0;  // index in zerosAt of the first zero at or after the start
        for (int start = 0; start < n; start++) {
            int k = zerosBefore;
            total += zerosAt[k] - start;  // substrings with no zeros always count
            for (int z = 1; k + z - 1 < m; z++) {
                // With z zeros, the substring needs at least z * z ones, so its end is at least this far on.
                long need = (long) start + (long) z * z + z - 1;
                if (need > n - 1) break;
                long lo = Math.max(zerosAt[k + z - 1], need);
                long hi = zerosAt[k + z] - 1;
                if (lo <= hi) total += hi - lo + 1;
            }
            if (s.charAt(start) == '0') zerosBefore++;
        }
        return (int) total;
    }
}
