/**
 * @param {number[]} nums
 * @param {number} numSlots
 * @return {number}
 */
function maxAndSum(nums, numSlots) {
    let states = 1;
    for (let i = 0; i < numSlots; i++) states *= 3;
    // Digit k of a state (base 3) is how many numbers slot k + 1 holds.
    let best = new Array(states).fill(-1);
    best[0] = 0;
    for (const x of nums) {
        const next = new Array(states).fill(-1);
        for (let state = 0; state < states; state++) {
            if (best[state] < 0) continue;
            let weight = 1;
            for (let slot = 1; slot <= numSlots; slot++) {
                if (Math.floor(state / weight) % 3 < 2) {
                    const target = state + weight;
                    next[target] = Math.max(next[target], best[state] + (x & slot));
                }
                weight *= 3;
            }
        }
        best = next;
    }
    return Math.max(...best);
}
