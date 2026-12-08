class Solution {
    public int minimumTime(int n, int[][] relations, int[] time) {
        List<List<Integer>> after = new ArrayList<>();
        for (int c = 0; c <= n; c++) after.add(new ArrayList<>());
        int[] waiting = new int[n + 1];
        int[] readyAt = new int[n + 1];
        for (int[] r : relations) {
            after.get(r[0]).add(r[1]);
            waiting[r[1]]++;
        }
        Deque<Integer> ready = new ArrayDeque<>();
        for (int c = 1; c <= n; c++) {
            if (waiting[c] == 0) ready.add(c);
        }
        int latest = 0;
        while (!ready.isEmpty()) {
            int course = ready.poll();
            int finish = readyAt[course] + time[course - 1];
            latest = Math.max(latest, finish);
            for (int next : after.get(course)) {
                readyAt[next] = Math.max(readyAt[next], finish);
                if (--waiting[next] == 0) ready.add(next);
            }
        }
        return latest;
    }
}
