class Solution {
    public int minReachable(int a, int b) {
        if (b <= 0) return a;
        int r = a % b;
        return Math.min(r, b - r);
    }
}
