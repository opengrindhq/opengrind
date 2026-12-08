function maxAlternatingSum(nums) {
    let even = 0, odd = -Infinity;
    for (const x of nums) {
        [even, odd] = [Math.max(even, odd - x), Math.max(odd, even + x)];
    }
    return Math.max(even, odd);
}
