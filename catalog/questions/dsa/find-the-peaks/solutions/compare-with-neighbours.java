class Solution {
    public int[] findPeaks(int[] mountain) {
        int[] peaks = new int[mountain.length];
        int count = 0;
        for (int i = 1; i + 1 < mountain.length; i++) {
            if (mountain[i] > mountain[i - 1] && mountain[i] > mountain[i + 1]) {
                peaks[count++] = i;
            }
        }
        return Arrays.copyOf(peaks, count);
    }
}
