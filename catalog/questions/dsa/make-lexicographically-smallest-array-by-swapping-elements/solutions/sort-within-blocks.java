class Solution {
    public int[] lexicographicallySmallestArray(int[] nums, int limit) {
        int n = nums.length;
        Integer[] order = new Integer[n];  // positions, from smallest value to largest
        for (int i = 0; i < n; i++) {
            order[i] = i;
        }
        Arrays.sort(order, (a, b) -> Integer.compare(nums[a], nums[b]));
        int[] ranked = new int[n];
        for (int i = 0; i < n; i++) {
            ranked[i] = nums[order[i]];
        }
        int[] answer = nums.clone();
        int start = 0;
        for (int end = 1; end <= n; end++) {
            int last = ranked[end - 1];  // the largest value in the block so far
            int gap = end < n ? ranked[end] - last : limit + 1;  // nothing left: the block must end
            if (gap > limit) {
                int[] positions = new int[end - start];
                for (int t = 0; t < positions.length; t++) {
                    positions[t] = order[start + t];
                }
                Arrays.sort(positions);
                for (int t = 0; t < positions.length; t++) {
                    int pos = positions[t];
                    int value = ranked[start + t];
                    answer[pos] = value;
                }
                start = end;
            }
        }
        return answer;
    }
}
