class Solution {
    private boolean isFree(int c, int[][] prerequisites, boolean[] taken) {
        for (int[] p : prerequisites)
            if (p[0] == c && !taken[p[1]]) return false;
        return true;
    }

    public int[] findOrder(int numCourses, int[][] prerequisites) {
        boolean[] taken = new boolean[numCourses];
        List<Integer> order = new ArrayList<>();
        while (order.size() < numCourses) {
            List<Integer> took = new ArrayList<>(); // what this pass takes
            List<Integer> skipped = new ArrayList<>(); // what this pass tries and has to leave for the next one
            for (int c = 0; c < numCourses; c++) {
                if (taken[c]) continue;
                if (isFree(c, prerequisites, taken)) {
                    taken[c] = true;
                    order.add(c);
                    took.add(c);
                } else {
                    skipped.add(c);
                }
            }
            if (took.isEmpty()) return new int[0]; // a whole pass took nothing, so no later pass can either
        }
        return order.stream().mapToInt(Integer::intValue).toArray();
    }
}
