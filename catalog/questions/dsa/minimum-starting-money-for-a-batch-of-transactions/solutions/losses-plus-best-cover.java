class Solution {
    public long startingMoney(int[][] transactions) {
        long totalLoss = 0;
        long bestCover = 0;
        for (int[] t : transactions) {
            int cost = t[0], cashback = t[1];
            totalLoss += Math.max(0, cost - cashback);
            bestCover = Math.max(bestCover, Math.min(cost, cashback));
        }
        return totalLoss + bestCover;
    }
}
