class Solution {
    public boolean canFinish(int numCourses, int[][] prerequisites) {
        int[] waiting = new int[numCourses];  // how many unfinished courses each one still needs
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
            int taken = ready.pop();
            done++;
            List<Integer> freed = new ArrayList<>();
            for (int later : unlocks.get(taken)) {
                waiting[later]--;
                if (waiting[later] == 0) {
                    freed.add(later);
                }
            }
            for (int course : freed) {
                ready.push(course);
            }
        }
        return done == numCourses;
    }
}
