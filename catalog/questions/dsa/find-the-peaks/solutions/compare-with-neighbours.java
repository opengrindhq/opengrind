class Solution {
    public int[] findPeaks(int[] mountain) {
        List<Integer> peaks = new ArrayList<>();
        for (int i = 1; i + 1 < mountain.length; i++) {  // the two ends never count
            int before = mountain[i - 1], value = mountain[i], after = mountain[i + 1];
            if (value > before && value > after) {
                peaks.add(i);
            }
        }
        return peaks.stream().mapToInt(Integer::intValue).toArray();
    }
}
