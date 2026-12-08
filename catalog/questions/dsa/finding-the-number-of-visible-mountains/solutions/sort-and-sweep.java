class Solution {
    public int visibleMountains(int[][] peaks) {
        int n = peaks.length;
        int[][] bases = new int[n][];
        for (int i = 0; i < n; i++) {
            bases[i] = new int[]{peaks[i][0] - peaks[i][1], peaks[i][0] + peaks[i][1]};
        }
        Arrays.sort(bases, (a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(b[1], a[1]));
        int visible = 0, furthest = 0;
        for (int i = 0; i < n; ) {
            int j = i;
            while (j < n && bases[j][0] == bases[i][0] && bases[j][1] == bases[i][1]) j++;
            int right = bases[i][1];
            if (right > furthest && j - i == 1) visible++;
            furthest = Math.max(furthest, right);
            i = j;
        }
        return visible;
    }
}
