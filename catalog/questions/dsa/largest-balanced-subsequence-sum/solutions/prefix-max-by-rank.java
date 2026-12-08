class Solution {
    public long largestBalancedSum(int[] nums) {
        int n = nums.length;
        long[] adjusted = new long[n];
        for (int i = 0; i < n; i++) adjusted[i] = (long) nums[i] - i;
        long[] keys = Arrays.stream(adjusted).distinct().sorted().toArray();
        int size = keys.length;
        long none = Long.MIN_VALUE / 4;
        long[] tree = new long[size + 1];
        Arrays.fill(tree, none);
        long answer = Long.MIN_VALUE;
        for (int i = 0; i < n; i++) {
            int rank = Arrays.binarySearch(keys, adjusted[i]) + 1;
            long before = none;
            for (int j = rank; j > 0; j -= j & -j) before = Math.max(before, tree[j]);
            long total = nums[i] + Math.max(0L, before);
            for (int j = rank; j <= size; j += j & -j) tree[j] = Math.max(tree[j], total);
            answer = Math.max(answer, total);
        }
        return answer;
    }
}
