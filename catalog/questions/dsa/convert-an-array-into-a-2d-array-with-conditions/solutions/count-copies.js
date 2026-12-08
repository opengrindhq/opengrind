/**
 * @param {number[]} nums
 * @return {number[][]}
 */
function findMatrix(nums) {
    const rows = [];
    const placed = new Map();  // value -> copies placed so far
    for (const x of nums) {
        const r = placed.get(x) || 0;
        if (r === rows.length) rows.push([]);
        rows[r].push(x);
        placed.set(x, r + 1);
    }
    return rows;
}
