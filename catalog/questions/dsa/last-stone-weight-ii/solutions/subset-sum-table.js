/**
 * @param {number[]} stones
 * @return {number}
 */
function lastStoneWeight(stones) {
    let total = 0;
    for (const weight of stones) total += weight;
    const reachable = new Array(total + 1).fill(false);  // reachable[s]: some pile of the stones so far weighs exactly s
    reachable[0] = true;
    for (const weight of stones) {
        for (let s = total; s >= weight; s--) {  // downward, so a stone never builds on itself
            const rest = s - weight;
            if (reachable[rest]) reachable[s] = true;
        }
    }
    // The two piles are closest when the lighter one is as heavy as it can be.
    let gap = total;
    for (let lighter = 0; lighter <= Math.floor(total / 2); lighter++) {
        if (reachable[lighter]) {
            const other = total - lighter;
            gap = other - lighter;
        }
    }
    return gap;
}
