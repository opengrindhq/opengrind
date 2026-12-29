function maxEqualShare(boxes, k) {
    const first = new Map([[0, 0]]);  // leftover -> the first running total that left it
    let total = 0;
    let best = -1;  // the largest total of a run that divides evenly
    for (const x of boxes) {
        total += x;
        const leftover = total % k;
        const before = first.get(leftover) ?? -1;
        if (before >= 0) {
            const held = total - before;  // what the run between the two totals holds
            best = Math.max(best, held);
        } else {
            first.set(leftover, total);
        }
    }
    return best >= 0 ? best / k : -1;
}
