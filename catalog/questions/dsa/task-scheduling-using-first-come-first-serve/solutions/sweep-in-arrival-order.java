class Solution {
    public int[] completionTimes(int[] starts, int[] durations) {
        int n = starts.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> starts[a] != starts[b] ? Integer.compare(starts[a], starts[b]) : Integer.compare(a, b));
        int[] finish = new int[n];
        long freeAt = 0;
        for (int i : order) {
            freeAt = Math.max(freeAt, starts[i]) + durations[i];
            finish[i] = (int) freeAt;
        }
        return finish;
    }
}
