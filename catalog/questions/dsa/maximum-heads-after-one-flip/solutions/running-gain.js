function maxHeads(arr) {
    let heads = 0;
    for (const x of arr) heads += x;
    let best = 0, run = 0;
    for (const x of arr) {
        run = Math.max(0, run + (x === 1 ? -1 : 1));
        best = Math.max(best, run);
    }
    return heads + best;
}
