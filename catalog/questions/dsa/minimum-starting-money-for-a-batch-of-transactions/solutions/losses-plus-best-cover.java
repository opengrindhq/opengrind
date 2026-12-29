class Solution {
    public long startingMoney(int[][] transactions) {
        long totalLoss = 0;
        long bestCover = 0;
        for (int[] t : transactions) {
            int cost = t[0], cashback = t[1];
            int loss = Math.max(0, cost - cashback); // gone for good
            int cover = Math.min(cost, cashback); // needed on hand, then paid back
            totalLoss += loss;
            bestCover = Math.max(bestCover, cover);
        }
        return totalLoss + bestCover;
    }
}
