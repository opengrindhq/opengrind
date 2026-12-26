/**
 * @param {number[]} nums
 * @return {number}
 */
function maxGcdPair(nums) {
    let best = 1;
    const n = nums.length;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            const g = gcd(nums[i], nums[j]);
            best = Math.max(best, g);
        }
    }
    return best;
}

function gcd(a, b) {
    while (b !== 0) {
        const left = a % b;
        a = b;
        b = left;
    }
    return a;
}
