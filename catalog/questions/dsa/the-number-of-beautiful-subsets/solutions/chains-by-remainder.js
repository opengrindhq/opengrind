function beautifulSubsets(nums, k) {
    const copies = new Map();
    for (const x of nums) copies.set(x, (copies.get(x) || 0) + 1);
    const sorted = [...copies.keys()].sort((a, b) => a - b);
    const chains = new Map();
    for (const value of sorted) {
        const remainder = value % k;
        if (!chains.has(remainder)) chains.set(remainder, []);
        chains.get(remainder).push(value);
    }
    let answer = 1;
    for (const values of chains.values()) {
        // Ways so far along this line: the last value is left out, or it is picked.
        let leftOut = 1, picked = 0, previous = null;
        for (const value of values) {
            // Any non-empty set of this value's positions can be picked.
            const ways = 2 ** copies.get(value) - 1;
            const newPicked = previous !== null && previous + k === value
                ? leftOut * ways
                : (leftOut + picked) * ways;
            leftOut = leftOut + picked;
            picked = newPicked;
            previous = value;
        }
        answer *= leftOut + picked;
    }
    return answer - 1;
}
