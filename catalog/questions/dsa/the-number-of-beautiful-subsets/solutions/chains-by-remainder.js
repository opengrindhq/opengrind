function beautifulSubsets(nums, k) {
    const copies = new Map();
    for (const x of nums) copies.set(x, (copies.get(x) || 0) + 1);
    // Values exactly k apart share a remainder, so each remainder gets its own line, smallest value first.
    const sorted = [...copies.keys()].sort((a, b) => a - b);
    const chains = new Map();
    for (const number of sorted) {
        const remainder = number % k;
        if (!chains.has(remainder)) chains.set(remainder, []);
        chains.get(remainder).push(number);
    }
    let answer = 1;
    for (const values of chains.values()) {
        // Groups so far along this line: those without the last value, and those with it.
        let leftOut = 1, picked = 0, previous = null;
        for (const value of values) {
            // Any non-empty set of this value's positions can be picked.
            const ways = 2 ** copies.get(value) - 1;
            const soFar = leftOut + picked;
            const clash = previous !== null && previous + k === value;
            const allowed = clash ? leftOut : soFar;
            leftOut = soFar;
            picked = allowed * ways;
            previous = value;
        }
        const lineTotal = leftOut + picked;
        answer *= lineTotal;
    }
    return answer - 1;
}
