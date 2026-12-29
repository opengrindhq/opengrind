function closestToTarget(arr, target) {
    let best = Math.abs(arr[0] - target);
    // The different ANDs of the ranges that end at the current position.
    let endingHere = new Set();
    for (const x of arr) {
        const candidates = [];
        for (const v of endingHere) candidates.push(v & x);  // every earlier range, longer by x
        candidates.push(x);                                  // and x as a range of its own
        endingHere = new Set(candidates);
        const gaps = [];
        for (const v of endingHere) gaps.push(Math.abs(v - target));
        best = Math.min(best, Math.min(...gaps));
    }
    return best;
}
