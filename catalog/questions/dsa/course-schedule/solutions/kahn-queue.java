class Solution {
    public boolean canFinish(int numCourses, int[][] prerequisites) {
        int[] waiting = new int[numCourses];
        List<List<Integer>> unlocks = new ArrayList<>();
        for (int i = 0; i < numCourses; i++) {
            unlocks.add(new ArrayList<>());
        }
        for (int[] pair : prerequisites) {
            waiting[pair[0]]++;
            unlocks.get(pair[1]).add(pair[0]);
        }
        Deque<Integer> ready = new ArrayDeque<>();
        for (int c = 0; c < numCourses; c++) {
            if (waiting[c] == 0) {
                ready.push(c);
            }
        }
        int done = 0;
        while (!ready.isEmpty()) {
            int c = ready.pop();
            done++;
            for (int next : unlocks.get(c)) {
                waiting[next]--;
                if (waiting[next] == 0) {
                    ready.push(next);
                }
            }
        }
        return done == numCourses;
    }
}
