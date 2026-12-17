class Solution {
    public boolean canFinish(int numCourses, int[][] prerequisites) {
        List<List<Integer>> unlocks = new ArrayList<>();
        for (int i = 0; i < numCourses; i++) {
            unlocks.add(new ArrayList<>());
        }
        for (int[] pair : prerequisites) {
            unlocks.get(pair[1]).add(pair[0]);
        }
        for (int start = 0; start < numCourses; start++) {
            boolean[] seen = new boolean[numCourses];
            Deque<Integer> stack = new ArrayDeque<>();
            for (int later : unlocks.get(start)) {
                stack.push(later);
            }
            while (!stack.isEmpty()) {
                int course = stack.pop();
                if (course == start) {
                    return false;  // the search came back round to where it began
                }
                if (!seen[course]) {
                    seen[course] = true;
                    for (int later : unlocks.get(course)) {
                        stack.push(later);
                    }
                }
            }
        }
        return true;
    }
}
