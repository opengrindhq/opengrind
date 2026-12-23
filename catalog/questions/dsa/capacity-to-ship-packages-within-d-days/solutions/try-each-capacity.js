/**
 * @param {number[]} weights
 * @param {number} days
 * @return {number}
 */
function shipWithinDays(weights, days) {
    // The heaviest package ships whole, so no smaller capacity can work.
    let heaviest = 0;
    for (const w of weights) {
        heaviest = Math.max(heaviest, w);
    }
    for (let capacity = heaviest; ; capacity++) {
        // Load greedily: a package starts a new day only when it would push the open day over the capacity.
        const loads = [[]];
        let load = 0;
        for (const w of weights) {
            const grown = load + w;
            if (grown > capacity) {
                loads.push([w]);
                load = w;
            } else {
                loads[loads.length - 1].push(w);
                load = grown;
            }
        }
        const needed = loads.length;
        if (needed <= days) {
            return capacity;
        }
    }
}
