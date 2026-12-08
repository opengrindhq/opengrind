class Solution {
    public int[] findErrorNums(int[] nums) {
        int n = nums.length;
        int[] seen = new int[n + 1];
        for (int x : nums) {
            seen[x]++;
        }
        int dup = 0, missing = 0;
        for (int v = 1; v <= n; v++) {
            if (seen[v] == 2) {
                dup = v;
            } else if (seen[v] == 0) {
                missing = v;
            }
        }
        return new int[]{dup, missing};
    }
}
