class Solution {
    public long waysToBuyPensPencils(int total, int cost1, int cost2) {
        // Loop over how many of the pricier item you buy; the cheaper item fills whatever money is left.
        long pricier = Math.max(cost1, cost2), cheaper = Math.min(cost1, cost2);
        long ways = 0;
        for (long spent = 0; spent <= total; spent += pricier) {
            ways += (total - spent) / cheaper + 1;
        }
        return ways;
    }
}
