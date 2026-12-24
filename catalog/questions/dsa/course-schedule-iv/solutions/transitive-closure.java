class Solution {
    public List<Boolean> checkIfPrerequisite(int numCourses, int[][] prerequisites, int[][] queries) {
        boolean[][] reach = new boolean[numCourses][numCourses];
        for (int[] pair : prerequisites) {
            reach[pair[0]][pair[1]] = true;
        }
        // Let each course take a turn as the middle stop: every course before it now reaches every course after it.
        for (int mid = 0; mid < numCourses; mid++) {
            List<Integer> before = new ArrayList<>();
            List<Integer> after = new ArrayList<>();
            for (int course = 0; course < numCourses; course++) {
                if (reach[course][mid]) before.add(course);
                if (reach[mid][course]) after.add(course);
            }
            for (int start : before) {
                for (int end : after) {
                    reach[start][end] = true;
                }
            }
        }
        List<Boolean> answers = new ArrayList<>();
        for (int[] query : queries) {
            answers.add(reach[query[0]][query[1]]);
        }
        return answers;
    }
}
