/**
 * @param {number[]} customers
 * @param {number} boardingCost
 * @param {number} runningCost
 * @return {number}
 */
function minOperationsMaxProfit(customers, boardingCost, runningCost) {
    let waiting = 0, boarded = 0, turns = 0, bestProfit = 0, bestTurns = -1;
    let i = 0;
    while (i < customers.length || waiting > 0) {
        if (i < customers.length) waiting += customers[i];
        i++;
        const boarding = Math.min(waiting, 4);
        waiting -= boarding;
        boarded += boarding;
        turns++;
        const profit = boarded * boardingCost - turns * runningCost;
        if (profit > bestProfit) {
            bestProfit = profit;
            bestTurns = turns;
        }
    }
    return bestTurns;
}
