/**
 * @param {number[]} nums
 * @param {number} maxDiff
 * @param {number[][]} queries
 * @return {number[]}
 */
function pathLengths(nums, maxDiff, queries) {
    const n = nums.length;
    // far[i] is the last node one edge can reach from i. Values are sorted, so that is a run.
    const far = new Array(n);
    let j = 0;
    for (let i = 0; i < n; i++) {
        j = Math.max(j, i);
        const limit = nums[i] + maxDiff;
        while (j + 1 < n && nums[j + 1] <= limit) j++;
        far[i] = j;
    }
    const answers = [];
    for (const [a, b] of queries) {
        const u = Math.min(a, b), v = Math.max(a, b);
        let cur = u, steps = 0;
        while (cur < v) {
            steps++;
            const landing = far[cur];
            if (landing === cur) {
                // No edge goes past this node, so v is out of reach.
                steps = -1;
                break;
            }
            cur = landing;
        }
        answers.push(steps);
    }
    return answers;
}
