/**
 * @param {number[]} nums
 * @param {number[][]} queries
 * @return {number[]}
 */
function minDifference(nums, queries) {
    const order = queries.map((_, i) => i).sort((x, y) => queries[x][1] - queries[y][1]);
    const last = new Array(101).fill(-1);
    const answers = new Array(queries.length).fill(-1);
    let at = 0;
    for (const qi of order) {
        const [l, r] = queries[qi];
        while (at <= r) {
            last[nums[at]] = at;
            at++;
        }
        let best = -1, prev = -1;
        for (let v = 1; v <= 100; v++) {
            if (last[v] >= l) {
                if (prev !== -1 && (best === -1 || v - prev < best)) best = v - prev;
                prev = v;
            }
        }
        answers[qi] = best;
    }
    return answers;
}
