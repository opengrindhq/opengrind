/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function countPairs(nums, k) {
    const gcd = (a, b) => (b === 0 ? a : gcd(b, a % b));
    const counts = new Map();
    for (const x of nums) {
        const g = gcd(x, k);
        counts.set(g, (counts.get(g) || 0) + 1);
    }
    const groups = [...counts.entries()];
    let total = 0;
    for (let a = 0; a < groups.length; a++) {
        const [g1, c1] = groups[a];
        if ((g1 * g1) % k === 0) total += (c1 * (c1 - 1)) / 2;
        for (let b = a + 1; b < groups.length; b++) {
            const [g2, c2] = groups[b];
            if ((g1 * g2) % k === 0) total += c1 * c2;
        }
    }
    return total;
}
