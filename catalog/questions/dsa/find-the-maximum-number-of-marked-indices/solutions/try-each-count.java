class Solution {
    public int maxNumOfMarkedIndices(int[] nums) {
        int[] values = nums.clone();
        Arrays.sort(values);
        int n = values.length;
        int best = 0;
        for (int pairs = 1; pairs <= n / 2; pairs++) {
            int[] smalls = Arrays.copyOfRange(values, 0, pairs);
            int start = n - pairs;
            int[] partners = Arrays.copyOfRange(values, start, n);
            int fitting = 0;
            while (fitting < pairs && 2L * smalls[fitting] <= partners[fitting]) {
                fitting++;
            }
            if (fitting < pairs) break;
            best = pairs;
        }
        return 2 * best;
    }
}
