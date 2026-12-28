/**
 * @param {number[]} nums
 * @param {number[][]} queries
 * @return {number}
 */
function minZeroArray(nums, queries) {
    // reach[j][s] is true when some choice of queries so far lowers position j by exactly s.
    const reach = nums.map((v) => {
        const row = new Array(v + 1).fill(false);
        row[0] = true;
        return row;
    });
    const done = () => nums.every((v, j) => reach[j][v]);
    if (done()) return 0;
    for (let k = 0; k < queries.length; k++) {
        const [left, right, val] = queries[k];
        for (let j = left; j <= right; j++) {
            const row = reach[j];
            // Downwards, so this query is counted at most once for each position.
            for (let s = nums[j]; s >= val; s--) {
                const rest = s - val;
                if (row[rest]) row[s] = true;
            }
        }
        if (done()) return k + 1;
    }
    return -1;
}
