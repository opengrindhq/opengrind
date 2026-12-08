class Solution {
    public int minConnectCost(int[] servers) {
        int lo = Integer.MAX_VALUE, hi = Integer.MIN_VALUE;
        for (int s : servers) {
            lo = Math.min(lo, s);
            hi = Math.max(hi, s);
        }
        return hi - lo;
    }
}
