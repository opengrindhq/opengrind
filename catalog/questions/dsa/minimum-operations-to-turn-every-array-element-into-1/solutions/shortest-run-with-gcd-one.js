/**
 * @param {number[]} nums
 * @return {number}
 */
function gcd(a, b) {
    while (b !== 0) {
        [a, b] = [b, a % b];
    }
    return a;
}

function minOperations(nums) {
    const n = nums.length;
    const ones = nums.filter(x => x === 1).length;
    if (ones > 0) return n - ones;

    let best = n + 1;
    for (let start = 0; start < n; start++) {
        let g = 0;
        for (let end = start; end < n; end++) {
            g = gcd(g, nums[end]);
            if (g === 1) {
                best = Math.min(best, end - start + 1);
                break;
            }
        }
    }
    if (best > n) return -1;
    return best - 1 + n - 1;
}
