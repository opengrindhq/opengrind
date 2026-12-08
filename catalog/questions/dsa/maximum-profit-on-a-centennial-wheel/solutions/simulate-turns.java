class Solution {
    public int minOperationsMaxProfit(int[] customers, int boardingCost, int runningCost) {
        long waiting = 0, boarded = 0, turns = 0, bestProfit = 0;
        int bestTurns = -1;
        int i = 0;
        while (i < customers.length || waiting > 0) {
            if (i < customers.length) waiting += customers[i];
            i++;
            long boarding = Math.min(waiting, 4L);
            waiting -= boarding;
            boarded += boarding;
            turns++;
            long profit = boarded * boardingCost - turns * runningCost;
            if (profit > bestProfit) {
                bestProfit = profit;
                bestTurns = (int) turns;
            }
        }
        return bestTurns;
    }
}
