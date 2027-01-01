class Solution {
    public long countOverlappingPairs(int[] start, int[] end) {
        int n = start.length;
        long count = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int laterStart = Math.max(start[i], start[j]);
                int earlierEnd = Math.min(end[i], end[j]);
                if (laterStart <= earlierEnd) count++;
            }
        }
        return count;
    }
}
