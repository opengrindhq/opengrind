class Solution {
    public int[] countZerosBetweenOnes(int[] nums, int[][] queries) {
        int n = nums.length;
        // prefix[i] is how many 1s sit before index i.
        int[] prefix = new int[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + nums[i];
        // nextOne[i] is the nearest 1 at or after index i, or n if there is none.
        int[] nextOne = new int[n + 1];
        nextOne[n] = n;
        for (int i = n - 1; i >= 0; i--) nextOne[i] = nums[i] == 1 ? i : nextOne[i + 1];
        // prevOne[i] is the nearest 1 at or before index i, or -1 if there is none.
        int[] prevOne = new int[n];
        int last = -1;
        for (int i = 0; i < n; i++) {
            if (nums[i] == 1) last = i;
            prevOne[i] = last;
        }
        int[] result = new int[queries.length];
        for (int k = 0; k < queries.length; k++) {
            int l = queries[k][0], r = queries[k][1];
            int first = nextOne[l];
            if (first > r) {
                result[k] = 0;
                continue;
            }
            int lastOne = prevOne[r];
            int upToLast = prefix[lastOne + 1];
            int beforeFirst = prefix[first];
            int ones = upToLast - beforeFirst;
            int span = lastOne - first + 1;
            result[k] = span - ones;
        }
        return result;
    }
}
