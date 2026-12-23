class Solution {
    public int[] findOrder(int numCourses, int[][] prerequisites) {
        int[] waiting = new int[numCourses]; // how many untaken courses each one still needs
        List<List<Integer>> unlocks = new ArrayList<>();
        for (int c = 0; c < numCourses; c++) unlocks.add(new ArrayList<>());
        for (int[] p : prerequisites) {
            waiting[p[0]]++;
            unlocks.get(p[1]).add(p[0]);
        }
        Deque<Integer> ready = new ArrayDeque<>();
        for (int c = 0; c < numCourses; c++)
            if (waiting[c] == 0) ready.add(c);
        List<Integer> order = new ArrayList<>();
        while (!ready.isEmpty()) {
            int course = ready.poll();
            order.add(course);
            List<Integer> freed = new ArrayList<>();
            for (int later : unlocks.get(course))
                if (--waiting[later] == 0) freed.add(later);
            ready.addAll(freed);
        }
        // A course left out waits on another one left out, so there is a loop.
        if (order.size() != numCourses) return new int[0];
        return order.stream().mapToInt(Integer::intValue).toArray();
    }
}
