class Solution {
    public int[][] findIsolated(int[][] intervals) {
        int[][] order = intervals.clone();
        Arrays.sort(order, (a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        int n = order.length;
        List<int[]> result = new ArrayList<>();
        int largestEnd = -1;
        for (int i = 0; i < n; i++) {
            int start = order[i][0], end = order[i][1];
            boolean hitsEarlier = largestEnd >= start;
            boolean hitsLater = i + 1 < n && order[i + 1][0] <= end;
            if (!hitsEarlier && !hitsLater) result.add(new int[]{start, end});
            largestEnd = Math.max(largestEnd, end);
        }
        return result.toArray(new int[0][]);
    }
}
