class Solution {
    public boolean[] allUniqueInRanges(int[] nums, int[][] queries) {
        boolean[] answers = new boolean[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int l = queries[q][0], r = queries[q][1];
            int length = r - l + 1;
            Set<Integer> seen = new HashSet<>();  // a set keeps each value once
            for (int i = l; i <= r; i++) seen.add(nums[i]);
            answers[q] = seen.size() == length;
        }
        return answers;
    }
}
