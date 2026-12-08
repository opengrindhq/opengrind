function countEqualDigitSumPairs(nums) {
    const seen = new Map();
    let pairs = 0;
    for (const x of nums) {
        let s = 0;
        for (let y = x; y > 0; y = Math.floor(y / 10)) s += y % 10;
        const before = seen.get(s) || 0;
        pairs += before;
        seen.set(s, before + 1);
    }
    return pairs > 0 ? pairs : -1;
}
