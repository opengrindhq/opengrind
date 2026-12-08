function isPossible(nums) {
    const unused = new Map();
    const runsEnding = new Map();
    const get = (m, k) => m.get(k) || 0;
    for (const x of nums) unused.set(x, get(unused, x) + 1);
    for (const x of nums) {
        if (get(unused, x) === 0) continue;  // already placed inside a run that started earlier
        unused.set(x, get(unused, x) - 1);
        if (get(runsEnding, x - 1) > 0) {
            runsEnding.set(x - 1, get(runsEnding, x - 1) - 1);
            runsEnding.set(x, get(runsEnding, x) + 1);
        } else if (get(unused, x + 1) > 0 && get(unused, x + 2) > 0) {
            unused.set(x + 1, get(unused, x + 1) - 1);
            unused.set(x + 2, get(unused, x + 2) - 1);
            runsEnding.set(x + 2, get(runsEnding, x + 2) + 1);
        } else {
            return false;
        }
    }
    return true;
}
