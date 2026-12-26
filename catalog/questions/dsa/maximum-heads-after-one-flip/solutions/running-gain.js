function maxHeads(arr) {
    let heads = 0;
    for (const x of arr) heads += x;
    let best = 0;  // flipping nothing gains 0
    let gain = 0;  // the gain of the open run, which ends at this coin
    for (const x of arr) {
        const score = x === 1 ? -1 : 1;
        const extended = gain + score;
        gain = Math.max(0, extended);  // below zero: drop the run
        best = Math.max(best, gain);
    }
    return heads + best;
}
