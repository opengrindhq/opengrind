/**
 * @param {number[]} nums
 * @return {number}
 */
function countBeautifulPairs(nums) {
    let total = 0;
    for (let i = 0; i < nums.length - 1; i++) {
        let leading = nums[i];
        while (leading >= 10) leading = Math.floor(leading / 10);
        for (let j = i + 1; j < nums.length; j++) {
            const last = nums[j] % 10;
            const shared = gcd(leading, last);
            if (shared === 1) total++;
        }
    }
    return total;
}

function gcd(a, b) {
    while (b !== 0) {
        [a, b] = [b, a % b];
    }
    return a;
}
