function unequalTriplets(nums) {
    const count = new Map();
    for (const x of nums) {
        count.set(x, (count.get(x) || 0) + 1);
    }
    let one = 0, two = 0, three = 0;
    for (const c of count.values()) {
        three += two * c;
        two += one * c;
        one += c;
    }
    return three;
}
