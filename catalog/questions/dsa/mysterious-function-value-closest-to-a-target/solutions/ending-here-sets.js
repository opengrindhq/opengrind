function closestToTarget(arr, target) {
    let best = Math.abs(arr[0] - target);
    let endingHere = new Set();
    for (const x of arr) {
        const next = new Set();
        for (const v of endingHere) next.add(v & x);
        next.add(x);
        endingHere = next;
        for (const v of endingHere) best = Math.min(best, Math.abs(v - target));
    }
    return best;
}
