/**
 * @param {number[][]} nums
 * @return {number[]}
 */
function intersection(nums) {
    const counts = new Array(1001).fill(0);
    for (const values of nums) {
        for (const v of values) {
            counts[v]++;
        }
    }
    // Values are distinct within a list, so a count equal to the number of lists means "in every list".
    const result = [];
    for (let v = 1; v <= 1000; v++) {
        if (counts[v] === nums.length) {
            result.push(v);
        }
    }
    return result;
}
