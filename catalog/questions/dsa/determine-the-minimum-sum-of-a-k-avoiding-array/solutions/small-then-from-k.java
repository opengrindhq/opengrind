class Solution {
    public int minimumSum(int n, int k) {
        int small = Math.min(n, k / 2);
        int rest = n - small;
        return small * (small + 1) / 2 + rest * k + rest * (rest - 1) / 2;
    }
}
