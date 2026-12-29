class Solution {
    public long waysToBuyPensPencils(int total, int cost1, int cost2) {
        // Try every pair of counts, one pair at a time, and count the pairs that fit.
        long ways = 0;
        long pens = 0;
        while (pens * cost1 <= total) {
            long pencils = 0;
            long price = pens * cost1;
            while (price <= total) {
                ways++;
                pencils++;
                price += cost2;
            }
            pens++;
        }
        return ways;
    }
}
