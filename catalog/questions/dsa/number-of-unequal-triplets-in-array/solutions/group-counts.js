function unequalTriplets(nums) {
    const count = new Map();
    for (const value of nums) {
        const size = (count.get(value) || 0) + 1;
        count.set(value, size);
    }
    let one = 0, two = 0, three = 0;
    for (const c of count.values()) {
        // Update the largest first so each value is used at most once.
        const newTriples = two * c;
        three += newTriples;
        const newPairs = one * c;
        two += newPairs;
        one += c;
    }
    return three;
}
