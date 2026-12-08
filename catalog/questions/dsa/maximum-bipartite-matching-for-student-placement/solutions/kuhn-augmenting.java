class Solution {
    private int[] jobHolder;

    public int maxPlacements(int[][] mat) {
        int n = mat[0].length;
        jobHolder = new int[n];
        Arrays.fill(jobHolder, -1);
        int placed = 0;
        for (int student = 0; student < mat.length; student++) {
            boolean[] visited = new boolean[n];
            if (trySearch(mat, student, visited)) placed++;
        }
        return placed;
    }

    private boolean trySearch(int[][] mat, int student, boolean[] visited) {
        for (int job = 0; job < mat[student].length; job++) {
            if (mat[student][job] == 1 && !visited[job]) {
                visited[job] = true;
                if (jobHolder[job] == -1 || trySearch(mat, jobHolder[job], visited)) {
                    jobHolder[job] = student;
                    return true;
                }
            }
        }
        return false;
    }
}
