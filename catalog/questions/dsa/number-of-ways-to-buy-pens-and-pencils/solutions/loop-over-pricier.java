class Solution {
    public long waysToBuyPensPencils(int total, int cost1, int cost2) {
        // Loop over how many of the pricier item you buy; the cheaper item fills whatever money is left.
        long pricier = Math.max(cost1, cost2), cheaper = Math.min(cost1, cost2);
        long ways = 0;
        long spent = 0;
        while (spent <= total) {
            long left = total - spent;
            long most = left / cheaper;
            long choices = most + 1;  // 0, 1, ... up to `most` of the cheaper item
            ways += choices;
            spent += pricier;
        }
        return ways;
    }
}
