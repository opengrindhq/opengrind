function maxHeads(arr) {
    let heads = 0;
    for (const x of arr) heads += x;
    let best = 0;
    const n = arr.length;
    for (let start = 0; start < n; start++) {
        let gain = 0;
        let startBest = 0;  // the best gain from this start, or 0 for flipping nothing
        for (let end = start; end < n; end++) {
            const score = arr[end] === 1 ? -1 : 1;
            gain += score;
            startBest = Math.max(startBest, gain);
            best = Math.max(best, gain);
        }
    }
    return heads + best;
}
