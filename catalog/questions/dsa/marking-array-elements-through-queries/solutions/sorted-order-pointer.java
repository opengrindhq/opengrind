class Solution {
    public long[] unmarkedSumArray(int[] nums, int[][] queries) {
        int n = nums.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> nums[a] != nums[b] ? Integer.compare(nums[a], nums[b]) : Integer.compare(a, b));

        boolean[] marked = new boolean[n];
        long total = 0;
        for (int x : nums) total += x;
        int pointer = 0;
        long[] answer = new long[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int index = queries[q][0];
            int k = queries[q][1];
            if (!marked[index]) {
                marked[index] = true;
                total -= nums[index];
            }
            int taken = 0;
            while (taken < k && pointer < n) {
                int i = order[pointer++];
                if (!marked[i]) {
                    marked[i] = true;
                    total -= nums[i];
                    taken++;
                }
            }
            answer[q] = total;
        }
        return answer;
    }
}
