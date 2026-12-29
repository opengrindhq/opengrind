class Solution {
    public long minCost(int[] houses) {
        long total = 0, balance = 0;
        for (int h : houses) {
            balance += h;
            long crossing = Math.abs(balance);
            total += crossing;
        }
        return total;
    }
}
