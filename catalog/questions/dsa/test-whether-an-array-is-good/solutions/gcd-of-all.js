function isGoodArray(nums) {
    const gcd = (a, b) => (b === 0 ? a : gcd(b, a % b));
    let common = 0;
    for (const x of nums) {
        common = gcd(common, x);
    }
    return common === 1;
}
