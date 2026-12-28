/**
 * @param {number[]} nums
 * @return {number}
 */
function findValidSplit(nums) {
    const gcd = (a, b) => {
        while (b > 0n) [a, b] = [b, a % b];
        return a;
    };
    // The products are far too big for a number, so every one of them is a BigInt.
    let total = 1n;
    for (const x of nums) total *= BigInt(x);
    let left = 1n;
    for (let i = 0; i < nums.length - 1; i++) {
        left *= BigInt(nums[i]);
        const right = total / left;
        const shared = gcd(left, right);
        if (shared === 1n) return i;
    }
    return -1;
}
