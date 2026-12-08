function countDistinctIntegers(nums) {
    const seen = new Set();
    for (const x of nums) {
        seen.add(x);
        let reversed = 0;
        for (let v = x; v > 0; v = Math.floor(v / 10)) reversed = reversed * 10 + (v % 10);
        seen.add(reversed);
    }
    return seen.size;
}
