/**
 * @param {number[]} gas
 * @param {number[]} cost
 * @return {number}
 */
function canCompleteCircuit(gas, cost) {
    const n = gas.length;
    for (let start = 0; start < n; start++) {
        let tank = 0;
        let finished = true;
        for (let k = 0; k < n; k++) {
            const i = (start + k) % n;
            tank += gas[i] - cost[i];
            if (tank < 0) {
                finished = false;
                break;
            }
        }
        if (finished) return start;
    }
    return -1;
}
