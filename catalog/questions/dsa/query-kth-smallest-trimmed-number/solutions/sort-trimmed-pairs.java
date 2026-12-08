class Solution {
    public int[] smallestTrimmedNumbers(String[] nums, int[][] queries) {
        int[] answer = new int[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int k = queries[q][0];
            final int trim = queries[q][1];
            Integer[] order = new Integer[nums.length];
            for (int i = 0; i < nums.length; i++) order[i] = i;
            Arrays.sort(order, (a, b) -> {
                String sa = nums[a].substring(nums[a].length() - trim);
                String sb = nums[b].substring(nums[b].length() - trim);
                int cmp = sa.compareTo(sb);
                return cmp != 0 ? cmp : Integer.compare(a, b);
            });
            answer[q] = order[k - 1];
        }
        return answer;
    }
}
