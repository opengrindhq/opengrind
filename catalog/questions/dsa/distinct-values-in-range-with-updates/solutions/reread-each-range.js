/**
 * @param {number[]} nums
 * @param {number[][]} ops
 * @return {number[]}
 */
function distinctInRanges(nums, ops) {
    const arr = [0].concat(nums); // positions start at 1, so slot 0 is unused
    const answers = [];
    for (const op of ops) {
        if (op[0] === 1) {
            const l = op[1], r = op[2];
            const seen = new Set();
            for (let position = l; position <= r; position++) seen.add(arr[position]);
            const distinct = seen.size;
            answers.push(distinct);
        } else {
            const p = op[1], newVal = op[2];
            arr[p] = newVal;
        }
    }
    return answers;
}
