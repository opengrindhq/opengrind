/**
 * @param {number[]} rewardValues
 * @return {number}
 */
function maxTotalReward(rewardValues) {
    const values = [...rewardValues].sort((a, b) => a - b);
    const top = 2 * values[values.length - 1];
    const reachable = new Array(top + 1).fill(false);
    reachable[0] = true;
    for (const value of values) {
        // A total can take this value only when it is below the value.
        for (let total = value - 1; total >= 0; total--) {
            if (reachable[total]) {
                reachable[total + value] = true;
            }
        }
    }
    for (let total = top; total > 0; total--) {
        if (reachable[total]) {
            return total;
        }
    }
    return 0;
}
