/**
 * @param {number[]} nums
 * @return {number}
 */
function countBeautifulPairs(nums) {
    const leadingCounts = new Array(10).fill(0);
    let total = 0;
    for (const x of nums) {
        const last = x % 10;
        let added = 0;
        for (let lead = 1; lead <= 9; lead++) {
            if (leadingCounts[lead] > 0 && gcd(lead, last) === 1) added += leadingCounts[lead];
        }
        total += added;
        let leading = x;
        while (leading >= 10) leading = Math.floor(leading / 10);
        leadingCounts[leading]++;
    }
    return total;
}

function gcd(a, b) {
    while (b !== 0) {
        [a, b] = [b, a % b];
    }
    return a;
}
