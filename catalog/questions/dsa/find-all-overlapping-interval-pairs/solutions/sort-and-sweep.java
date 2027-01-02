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
            List<Integer> running = new ArrayList<>();
            for (int k : active) {
                if (intervals[k][1] > start) running.add(k);
            }
            for (int k : running) pairs.add(List.of(Math.min(k, j), Math.max(k, j)));
            active = running;
            active.add(j);
        }
        return pairs;
    }
}
