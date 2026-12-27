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
            for (int[] span : spans) {
                if (!merged.isEmpty() && span[0] <= merged.get(merged.size() - 1)[1]) {
                    int[] last = merged.get(merged.size() - 1);
                    last[1] = Math.max(last[1], span[1]);
                } else {
                    merged.add(new int[]{span[0], span[1]});
                }
            }
            for (int[] stretch : merged) {
                events.add(new int[]{stretch[0], 1});
                // The end itself is still free time, so this person is gone one moment later.
                events.add(new int[]{stretch[1] + 1, -1});
            }
        }
        List<int[]> ordered = new ArrayList<>(events);
        ordered.sort((a, b) -> a[0] != b[0] ? Integer.compare(a[0], b[0]) : Integer.compare(a[1], b[1]));
        int free = 0;
        for (int[] ev : ordered) {
            int change = ev[1];
            free += change;
            if (free == k) return true;
        }
        return false;
    }
}
