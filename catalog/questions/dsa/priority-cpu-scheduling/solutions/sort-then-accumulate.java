class Solution {
    public List<List<Integer>> prioritySchedule(int[] burst, int[] priority) {
        int n = burst.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        // Highest priority first; equal priorities keep the lower position first.
        Arrays.sort(order, (a, b) -> priority[a] != priority[b] ? priority[b] - priority[a] : a - b);
        List<Integer> waiting = new ArrayList<>(Collections.nCopies(n, 0));
        List<Integer> turnaround = new ArrayList<>(Collections.nCopies(n, 0));
        int elapsed = 0;
        for (int i : order) {
            waiting.set(i, elapsed);
            elapsed += burst[i];
            turnaround.set(i, elapsed);
        }
        return Arrays.asList(waiting, turnaround);
    }
}
