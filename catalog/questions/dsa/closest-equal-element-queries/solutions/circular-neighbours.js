/**
 * @param {number[]} nums
 * @param {number[]} queries
 * @return {number[]}
 */
function solveQueries(nums, queries) {
    const n = nums.length;
    const positions = new Map();
    nums.forEach((value, index) => {
        if (!positions.has(value)) positions.set(value, []);
        positions.get(value).push(index);
    });
    const best = new Array(n).fill(-1);
    for (const group of positions.values()) {
        const m = group.length;
        if (m < 2) continue;
        for (let t = 0; t < m; t++) {
            const i = group[t];
            const after = group[(t + 1) % m];
            const before = group[(t - 1 + m) % m];
            const forward = (after - i + n) % n;
            const backward = (i - before + n) % n;
            best[i] = Math.min(forward, backward);
        }
    }
    return queries.map((q) => best[q]);
}
