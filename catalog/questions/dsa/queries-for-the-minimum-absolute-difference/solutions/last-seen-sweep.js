/**
 * @param {number[]} nums
 * @param {number[][]} queries
 * @return {number[]}
 */
function minDifference(nums, queries) {
    const order = queries.map((_, i) => i).sort((x, y) => queries[x][1] - queries[y][1]); // smallest right end first
    const last = new Array(101).fill(-1); // last[v]: the last index where v was read, -1 before the first
    const answers = new Array(queries.length).fill(-1);
    let at = 0;
    for (const qi of order) {
        const [l, r] = queries[qi];
        while (at <= r) {
            const value = nums[at];
            last[value] = at;
            at++;
        }
        const values = []; // each value inside the window, in order
        for (let v = 1; v <= 100; v++) {
            if (last[v] >= l) values.push(v);
        }
        let best = -1;
        for (let i = 0; i + 1 < values.length; i++) {
            if (best === -1 || values[i + 1] - values[i] < best) {
                const low = values[i], high = values[i + 1]; // the closest pair so far
                best = high - low;
            }
        }
        answers[qi] = best;
    }
    return answers;
}
