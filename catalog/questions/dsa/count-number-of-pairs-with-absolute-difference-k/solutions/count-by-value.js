function countKDifference(nums, k) {
    const copies = new Map();
    for (const x of nums) copies.set(x, (copies.get(x) || 0) + 1);
    let pairs = 0;
    for (const [value, count] of copies) {
        // Look only k above, never k below: each pair is counted once, from its smaller value.
        const partner = value + k;
        const matches = copies.get(partner) || 0;
        const added = count * matches;
        pairs += added;
    }
    return pairs;
}
