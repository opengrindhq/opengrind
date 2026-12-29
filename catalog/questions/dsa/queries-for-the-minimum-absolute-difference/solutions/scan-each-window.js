/**
 * @param {number[]} nums
 * @param {number[][]} queries
 * @return {number[]}
 */
function minDifference(nums, queries) {
    const answers = [];
    for (const [l, r] of queries) {
        const distinct = new Set();
        for (let at = l; at <= r; at++) distinct.add(nums[at]);
        const values = [...distinct].sort((x, y) => x - y); // each different value once, in order
        let best = -1;
        for (let i = 0; i + 1 < values.length; i++) {
            const low = values[i], high = values[i + 1];
            const gap = high - low;
            if (best === -1 || gap < best) best = gap;
        }
        answers.push(best);
    }
    return answers;
}
