class Solution {
    public int[] countZerosBetweenOnes(int[] nums, int[][] queries) {
        int n = nums.length;
        int[] prefix = new int[n + 1], nextOne = new int[n + 1], prevOne = new int[n];
        nextOne[n] = n;
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        for (int i = n - 1; i >= 0; i--) nextOne[i] = nums[i] == 1 ? i : nextOne[i + 1];
        int last = -1;
        for (int i = 0; i < n; i++) {
            if (nums[i] == 1) last = i;
            prevOne[i] = last;
        }
        int[] result = new int[queries.length];
        for (int k = 0; k < queries.length; k++) {
            int first = nextOne[queries[k][0]], right = queries[k][1];
            if (first > right) continue;
            int lastOne = prevOne[right];
            int ones = prefix[lastOne + 1] - prefix[first];
            result[k] = (lastOne - first + 1) - ones;
        }
        return result;
    }
}
