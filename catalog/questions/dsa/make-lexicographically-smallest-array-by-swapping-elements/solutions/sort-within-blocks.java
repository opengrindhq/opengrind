class Solution {
    public int[] lexicographicallySmallestArray(int[] nums, int limit) {
        int n = nums.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) {
            order[i] = i;
        }
        Arrays.sort(order, (a, b) -> Integer.compare(nums[a], nums[b]));
        int[] answer = nums.clone();
        int start = 0;
        for (int end = 1; end <= n; end++) {
            if (end == n || (long) nums[order[end]] - nums[order[end - 1]] > limit) {
                int size = end - start;
                int[] positions = new int[size];
                int[] values = new int[size];
                for (int t = 0; t < size; t++) {
                    positions[t] = order[start + t];
                    values[t] = nums[positions[t]];
                }
                Arrays.sort(positions);
                Arrays.sort(values);
                for (int t = 0; t < size; t++) {
                    answer[positions[t]] = values[t];
                }
                start = end;
            }
        }
        return answer;
    }
}
