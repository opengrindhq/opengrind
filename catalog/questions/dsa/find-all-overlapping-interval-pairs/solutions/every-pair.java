class Solution {
    public List<List<Integer>> findOverlappingPairs(int[][] intervals) {
        int n = intervals.length;
        List<List<Integer>> pairs = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            int start = intervals[i][0], end = intervals[i][1];
            for (int j = i + 1; j < n; j++) {
                if (intervals[j][0] < end && start < intervals[j][1]) pairs.add(List.of(i, j));
            }
        }
        return pairs;
    }
}
