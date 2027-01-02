class Solution {
    public int visibleMountains(int[][] peaks) {
        int n = peaks.length;
        int[][] bases = new int[n][];
        for (int i = 0; i < n; i++) {
            bases[i] = new int[]{peaks[i][0] - peaks[i][1], peaks[i][0] + peaks[i][1]};
        }
        // Equal left ends put the longer base first, so a shorter one behind it is seen as hidden.
        Arrays.sort(bases, (a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(b[1], a[1]));
        int visible = 0, furthest = 0;
        for (int i = 0; i < n; ) {
            int j = i;
            while (j < n && bases[j][0] == bases[i][0] && bases[j][1] == bases[i][1]) j++;
            int right = bases[i][1], copies = j - i;  // copies sit side by side after the sort
            if (right > furthest && copies == 1) visible++;
            furthest = Math.max(furthest, right);
            i = j;
        }
        return visible;
    }
}
