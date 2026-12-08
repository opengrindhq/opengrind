class Solution {
    public List<List<Integer>> findOverlappingPairs(int[][] intervals) {
        int n = intervals.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(intervals[a][0], intervals[b][0]));
        List<Integer> active = new ArrayList<>();
        List<List<Integer>> pairs = new ArrayList<>();
        for (int j : order) {
            int start = intervals[j][0];
            active.removeIf(k -> intervals[k][1] <= start);
            for (int k : active) pairs.add(List.of(Math.min(k, j), Math.max(k, j)));
            active.add(j);
        }
        return pairs;
    }
}
