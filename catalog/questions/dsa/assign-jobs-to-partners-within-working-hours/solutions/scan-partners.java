class Solution {
    public int[] assignJobs(int[][] partners, int[][] jobs) {
        int[] result = new int[jobs.length];
        for (int j = 0; j < jobs.length; j++) {
            int s = jobs[j][0], e = jobs[j][1];
            int answer = -1;
            for (int i = 0; i < partners.length; i++) {
                int start = partners[i][0], end = partners[i][1];
                if (start <= s && e <= end) {
                    answer = i;
                    break;
                }
            }
            result[j] = answer;
        }
        return result;
    }
}
