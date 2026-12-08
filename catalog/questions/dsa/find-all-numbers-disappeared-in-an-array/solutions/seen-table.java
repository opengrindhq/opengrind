class Solution {
    public int[] findDisappearedNumbers(int[] nums) {
        int n = nums.length;
        boolean[] seen = new boolean[n + 1];
        for (int x : nums) seen[x] = true;
        int count = 0;
        for (int v = 1; v <= n; v++) {
            if (!seen[v]) count++;
        }
        int[] missing = new int[count];
        int k = 0;
        for (int v = 1; v <= n; v++) {
            if (!seen[v]) missing[k++] = v;
        }
        return missing;
    }
}
