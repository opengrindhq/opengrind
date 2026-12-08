class Solution {
    public List<Boolean> checkIfPrerequisite(int numCourses, int[][] prerequisites, int[][] queries) {
        boolean[][] reach = new boolean[numCourses][numCourses];
        for (int[] pre : prerequisites) {
            reach[pre[0]][pre[1]] = true;
        }
        for (int mid = 0; mid < numCourses; mid++) {
            for (int start = 0; start < numCourses; start++) {
                if (!reach[start][mid]) continue;
                for (int end = 0; end < numCourses; end++) {
                    if (reach[mid][end]) reach[start][end] = true;
                }
            }
        }
        List<Boolean> result = new ArrayList<>();
        for (int[] query : queries) {
            result.add(reach[query[0]][query[1]]);
        }
        return result;
    }
}
