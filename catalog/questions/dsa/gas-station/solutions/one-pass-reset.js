/**
 * @param {number[]} gas
 * @param {number[]} cost
 * @return {number}
 */
function canCompleteCircuit(gas, cost) {
    let total = 0, tank = 0, start = 0;
    for (let i = 0; i < gas.length; i++) {
        const step = gas[i] - cost[i];
        total += step;
        const arrive = tank + step;  // fuel left on reaching the next stop
        if (arrive < 0) {
            // No stop from the old start up to here can begin the lap, so the next stop is the new candidate.
            start = i + 1;
            tank = 0;
        } else {
            tank = arrive;
        }
    }
    return total >= 0 ? start : -1;
}
