class Solution {
    public long minCost(int[] houses) {
        long total = 0, balance = 0;
        for (int h : houses) {
            balance += h;
            total += Math.abs(balance);
        }
        return total;
    }
}
