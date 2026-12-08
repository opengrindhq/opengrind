class Solution {
    public boolean commonFreeTime(int[][] people) {
        int k = people.length;
        List<int[]> events = new ArrayList<>();
        for (int[] flat : people) {
            int m = flat.length / 2;
            int[][] spans = new int[m][2];
            for (int i = 0; i < m; i++) {
                spans[i][0] = flat[2 * i];
                spans[i][1] = flat[2 * i + 1];
            }
            Arrays.sort(spans, (a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
            List<int[]> merged = new ArrayList<>();
            for (int[] sp : spans) {
                if (!merged.isEmpty() && sp[0] <= merged.get(merged.size() - 1)[1]) {
                    int[] last = merged.get(merged.size() - 1);
                    last[1] = Math.max(last[1], sp[1]);
                } else {
                    merged.add(new int[]{sp[0], sp[1]});
                }
            }
            for (int[] mg : merged) {
                events.add(new int[]{mg[0], 1});
                events.add(new int[]{mg[1] + 1, -1});
            }
        }
        events.sort((a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        int cur = 0;
        for (int[] ev : events) {
            cur += ev[1];
            if (cur == k) return true;
        }
        return false;
    }
}
