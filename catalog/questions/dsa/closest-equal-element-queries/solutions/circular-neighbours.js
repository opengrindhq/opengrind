/**
 * @param {number[]} nums
 * @param {number[]} queries
 * @return {number[]}
 */
function solveQueries(nums, queries) {
    const n = nums.length;
    const positions = new Map();
    nums.forEach((value, i) => {
        if (!positions.has(value)) positions.set(value, []);
        positions.get(value).push(i);
    });
    const best = new Array(n).fill(-1);
    for (const group of positions.values()) {
        const m = group.length;
        if (m < 2) continue;
        for (let t = 0; t < m; t++) {
            const i = group[t];
            const forward = (((group[(t + 1) % m] - i) % n) + n) % n;
            const backward = (((i - group[(t - 1 + m) % m]) % n) + n) % n;
            best[i] = Math.min(forward, backward);
        }
    }
    return queries.map((q) => best[q]);
}
