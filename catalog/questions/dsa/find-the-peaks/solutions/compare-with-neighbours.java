class Solution {
    public int[] findPeaks(int[] mountain) {
        int[] peaks = new int[mountain.length];
        int count = 0;
        for (int i = 1; i + 1 < mountain.length; i++) {  // the two ends never count
            int before = mountain[i - 1], value = mountain[i], after = mountain[i + 1];
            if (value > before && value > after) {
                peaks[count++] = i;
            }
        }
        return Arrays.copyOf(peaks, count);
    }
}
