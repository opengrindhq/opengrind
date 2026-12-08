class Solution {
    public int[] findOrder(int numCourses, int[][] prerequisites) {
        int[] waiting = new int[numCourses];
        List<List<Integer>> unlocks = new ArrayList<>();
        for (int c = 0; c < numCourses; c++) unlocks.add(new ArrayList<>());
        for (int[] p : prerequisites) {
            waiting[p[0]]++;
            unlocks.get(p[1]).add(p[0]);
        }
        Deque<Integer> ready = new ArrayDeque<>();
        for (int c = 0; c < numCourses; c++)
            if (waiting[c] == 0) ready.add(c);
        int[] order = new int[numCourses];
        int taken = 0;
        while (!ready.isEmpty()) {
            int c = ready.poll();
            order[taken++] = c;
            for (int nxt : unlocks.get(c))
                if (--waiting[nxt] == 0) ready.add(nxt);
        }
        return taken == numCourses ? order : new int[0];
    }
}
