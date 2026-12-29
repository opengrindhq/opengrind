/**
 * @param {number[]} nums
 * @param {number} k
 * @param {number} op1
 * @param {number} op2
 * @return {number}
 */
function minArraySum(nums, k, op1, op2) {
    // options[i]: what value i can become, as [halvings used, subtractions used, the value left].
    const options = [];
    for (const x of nums) {
        const half = Math.ceil(x / 2);
        const results = [[0, 0, x], [1, 0, half]];
        const both = [];
        if (x >= k) {
            const lower = x - k;
            results.push([0, 1, lower]);
            both.push(Math.ceil(lower / 2));
        }
        if (half >= k) both.push(half - k);
        if (both.length) results.push([1, 1, Math.min(...both)]);
        options.push(results);
    }

    let best = Infinity;
    const after = nums.slice();

    function choose(i, a, b) {
        // Values before i are decided, with a halvings and b subtractions used on them.
        if (i === nums.length) {
            const total = after.reduce((sum, value) => sum + value, 0);
            best = Math.min(best, total);
            return;
        }
        for (const [halvings, subtractions, value] of options[i]) {
            if (a + halvings <= op1 && b + subtractions <= op2) {
                after[i] = value;
                choose(i + 1, a + halvings, b + subtractions);
            }
        }
    }

    choose(0, 0, 0);
    return best;
}
