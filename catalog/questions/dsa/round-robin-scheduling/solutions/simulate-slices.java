class Solution {
    public int[] roundRobin(int[] arrival, int[] burst, int quantum) {
        int n = arrival.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> arrival[a] != arrival[b]
                ? Integer.compare(arrival[a], arrival[b])
                : Integer.compare(a, b));
        int[] remaining = burst.clone();
        int[] done = new int[n];
        ArrayDeque<Integer> line = new ArrayDeque<>();
        int now = 0, p = 0;
        while (p < n || !line.isEmpty()) {
            if (line.isEmpty()) now = Math.max(now, arrival[order[p]]);
            while (p < n && arrival[order[p]] <= now) line.addLast(order[p++]);
            int i = line.pollFirst();
            int run = Math.min(quantum, remaining[i]);
            int start = now;
            now = start + run;
            remaining[i] -= run;
            while (p < n && arrival[order[p]] <= now) line.addLast(order[p++]);
            if (remaining[i] > 0) line.addLast(i);
            else done[i] = now;
        }
        return done;
    }
}
