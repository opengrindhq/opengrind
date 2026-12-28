class Solution {
    private int[] jobHolder;

    public int maxPlacements(int[][] mat) {
        int n = mat[0].length;
        jobHolder = new int[n];
        Arrays.fill(jobHolder, -1);
        int placed = 0;
        for (int newcomer = 0; newcomer < mat.length; newcomer++) {
            boolean[] visited = new boolean[n];
            boolean gotJob = tryStudent(mat, newcomer, visited);
            if (gotJob) placed++;
        }
        return placed;
    }

    private boolean tryStudent(int[][] mat, int student, boolean[] visited) {
        for (int job = 0; job < mat[student].length; job++) {
            if (mat[student][job] == 1 && !visited[job]) {
                visited[job] = true;
                int holder = jobHolder[job];
                if (holder == -1 || tryStudent(mat, holder, visited)) {
                    jobHolder[job] = student;
                    return true;
                }
            }
        }
        return false;
    }
}
