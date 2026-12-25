/**
 * @param {number[]} nums
 * @return {number[][]}
 */
function findMatrix(nums) {
    const rows = [];
    for (const x of nums) {
        let joined = false;
        for (const row of rows) {
            if (!row.includes(x)) {
                row.push(x);
                joined = true;
                break;
            }
        }
        if (!joined) rows.push([x]);
    }
    return rows;
}
