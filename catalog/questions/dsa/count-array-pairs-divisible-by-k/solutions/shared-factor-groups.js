/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function countPairs(nums, k) {
    // Only the part of each number that it shares with k decides whether a pair works.
    const counts = new Map();
    for (const x of nums) {
        const shared = gcd(x, k);
        counts.set(shared, (counts.get(shared) || 0) + 1);
    }

    const groups = [...counts.entries()];
    let total = 0;
    for (let a = 0; a < groups.length; a++) {
        const [g1, c1] = groups[a];
        for (let b = a; b < groups.length; b++) {
            const [g2, c2] = groups[b];
            const product = g1 * g2;
            let pairs = 0;
            if (product % k === 0) {
                pairs = a === b ? (c1 * (c1 - 1)) / 2 : c1 * c2;
            }
            total += pairs;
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
