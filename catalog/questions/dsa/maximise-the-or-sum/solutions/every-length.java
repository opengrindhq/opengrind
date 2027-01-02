class Solution {
    public int maxOrSum(int[] arr1, int[] arr2) {
        int n = arr1.length;
        // For each length, the largest OR of a run that long, and the two added.
        int[] best1 = new int[n + 1];
        int[] best2 = new int[n + 1];
        int[] score = new int[n + 1];
        for (int start = 0; start < n; start++) {
            int or1 = 0, or2 = 0;
            for (int end = start; end < n; end++) {
                or1 |= arr1[end];  // the OR of arr1 from start to end
                or2 |= arr2[end];
                int length = end - start + 1;
                best1[length] = Math.max(best1[length], or1);
                best2[length] = Math.max(best2[length], or2);
                score[length] = best1[length] + best2[length];
            }
        }
        int answer = 0;
        for (int s : score) answer = Math.max(answer, s);
        return answer;
    }
}
