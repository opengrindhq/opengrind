class Solution {
    public List<Boolean> checkIfPrerequisite(int numCourses, int[][] prerequisites, int[][] queries) {
        List<List<Integer>> after = new ArrayList<>();
        for (int course = 0; course < numCourses; course++) {
            after.add(new ArrayList<>());
        }
        for (int[] pair : prerequisites) {
            after.get(pair[0]).add(pair[1]);
        }
        List<Boolean> answers = new ArrayList<>();
        for (int[] query : queries) {
            int u = query[0], v = query[1];
            boolean[] seen = new boolean[numCourses];
            seen[u] = true;
            Deque<Integer> stack = new ArrayDeque<>();
            stack.push(u);
            boolean found = false;
            while (!stack.isEmpty() && !found) {
                int course = stack.pop();
                for (int nxt : after.get(course)) {
                    if (nxt == v) {
                        found = true;
                        break;
                    }
                    if (!seen[nxt]) {
                        seen[nxt] = true;
                        stack.push(nxt);
                    }
                }
            }
            answers.add(found);
        }
        return answers;
    }
}
