class Solution {
    public boolean isGood(int[] nums) {
        int n = 0;
        for (int x : nums) n = Math.max(n, x);
        if (nums.length != n + 1) return false;
        int[] counts = new int[n + 1];
        for (int x : nums) counts[x]++;
        for (int v = 1; v < n; v++) {
            if (counts[v] != 1) return false;
        }
        return counts[n] == 2;
    }
}
