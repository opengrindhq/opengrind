class Solution {
    public int[] findPeaks(int[] mountain) {
        // First pass: keep the positions taller than the one before.
        List<Integer> rises = new ArrayList<>();
        for (int i = 1; i + 1 < mountain.length; i++) {
            int before = mountain[i - 1], value = mountain[i];
            if (value > before) {
                rises.add(i);
            }
        }
        // Second pass: of those, keep the ones taller than the one after.
        int[] peaks = new int[rises.size()];
        int count = 0;
        for (int kept : rises) {
            int height = mountain[kept], after = mountain[kept + 1];
            if (height > after) {
                peaks[count++] = kept;
            }
        }
        return Arrays.copyOf(peaks, count);
    }
}
