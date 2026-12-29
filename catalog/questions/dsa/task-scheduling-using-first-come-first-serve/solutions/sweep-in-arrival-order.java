class Solution {
    public int[] completionTimes(int[] starts, int[] durations) {
        int n = starts.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> starts[a] != starts[b] ? Integer.compare(starts[a], starts[b]) : Integer.compare(a, b));
        int[] finish = new int[n];
        int freeAt = 0;  // when the processor can take another task
        for (int i : order) {
            int begin = Math.max(freeAt, starts[i]);  // wait for the processor, or for the task to arrive
            freeAt = begin + durations[i];
            finish[i] = freeAt;
        }
        return finish;
    }
}
