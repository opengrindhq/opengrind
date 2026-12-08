class Solution {
    public long countOverlappingPairs(int[] start, int[] end) {
        int n = start.length;
        int[] starts = start.clone();
        int[] ends = end.clone();
        Arrays.sort(starts);
        Arrays.sort(ends);
        long gaps = 0;
        int j = 0;
        for (int s : starts) {
            while (j < n && ends[j] < s) j++;
            gaps += j;
        }
        long total = (long) n * (n - 1) / 2;
        return total - gaps;
    }
}
