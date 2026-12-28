class Solution {
    public int[] maximumSumQueries(int[] nums1, int[] nums2, int[][] queries) {
        int[] answer = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int x = queries[i][0], y = queries[i][1];
            int best = -1;
            for (int j = 0; j < nums1.length; j++) {
                int a = nums1[j], b = nums2[j];
                if (a >= x && b >= y && a + b > best) {
                    best = a + b;
                }
            }
            answer[i] = best;
        }
        return answer;
    }
}
