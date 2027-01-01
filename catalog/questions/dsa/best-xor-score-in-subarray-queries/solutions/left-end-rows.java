class Solution {
    public int[] maximumSubarrayXor(int[] nums, int[][] queries) {
        int n = nums.length;
        // Group the queries by their left end, so one pass from the right answers them all.
        List<int[]>[] asked = new List[n];
        for (int i = 0; i < n; i++) {
            asked[i] = new ArrayList<>();
        }
        for (int i = 0; i < queries.length; i++) {
            asked[queries[i][0]].add(new int[]{queries[i][1], i});
        }
        int[] answer = new int[queries.length];
        int[] scoreBelow = new int[n];
        int[] bestBelow = new int[n];
        for (int lo = n - 1; lo >= 0; lo--) {
            int[] score = new int[n];
            int[] best = new int[n];
            score[lo] = nums[lo];
            for (int hi = lo + 1; hi < n; hi++) {
                int withoutLast = score[hi - 1];
                int withoutFirst = scoreBelow[hi];
                score[hi] = withoutLast ^ withoutFirst;
            }
            int startsHere = 0; // the best score of a subarray that starts at lo and ends by hi
            for (int hi = lo; hi < n; hi++) {
                startsHere = Math.max(startsHere, score[hi]);
                int startsLater = bestBelow[hi];
                best[hi] = Math.max(startsHere, startsLater);
            }
            for (int[] q : asked[lo]) {
                answer[q[1]] = best[q[0]];
            }
            scoreBelow = score;
            bestBelow = best;
        }
        return answer;
    }
}
