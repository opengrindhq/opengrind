/**
 * @param {number[]} nums
 * @param {number} numSlots
 * @return {number}
 */
function maxAndSum(nums, numSlots) {
    const states = 3 ** numSlots;
    // A state is a base-3 number: digit k is how many numbers slot k + 1 holds (0, 1 or 2).
    // best[state] is the highest score that fills the slots this way, or -1 if nothing does yet.
    let best = new Array(states).fill(-1);
    best[0] = 0;
    for (const x of nums) {
        const next = new Array(states).fill(-1); // a fresh table, so x is placed exactly once
        for (let state = 0; state < states; state++) {
            if (best[state] < 0) continue;
            let weight = 1;
            for (let slot = 1; slot <= numSlots; slot++) {
                if (Math.floor(state / weight) % 3 < 2) { // this slot has a free place
                    const target = state + weight;
                    const gain = x & slot;
                    const total = best[state] + gain;
                    next[target] = Math.max(next[target], total);
                }
                weight *= 3;
            }
        }
        best = next;
    }
    return Math.max(...best);
}
