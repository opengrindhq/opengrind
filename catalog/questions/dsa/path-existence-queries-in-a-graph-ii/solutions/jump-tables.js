/**
 * @param {number[]} nums
 * @param {number} maxDiff
 * @param {number[][]} queries
 * @return {number[]}
 */
function pathLengths(nums, maxDiff, queries) {
    const n = nums.length;
    let levels = 1;
    while ((1 << levels) <= n) levels++;
    // far[i] is the last node one edge can reach from i. Values are sorted, so that is a run.
    const far = new Array(n);
    let j = 0;
    for (let i = 0; i < n; i++) {
        if (j < i) j = i;
        const limit = nums[i] + maxDiff;
        while (j + 1 < n && nums[j + 1] <= limit) j++;
        far[i] = j;
    }
    // up[k][i] is where 2^k farthest jumps from i land.
    const up = [far];
    for (let level = 1; level < levels; level++) {
        const prev = up[level - 1];
        up.push(prev.map((p) => prev[p]));
    }
    // Neighbours share a group exactly when one edge joins them.
    const group = new Array(n).fill(0);
    for (let i = 1; i < n; i++) {
        group[i] = far[i - 1] >= i ? group[i - 1] : group[i - 1] + 1;
    }
    const answers = [];
    for (const [a, b] of queries) {
        let u = a, v = b;
        if (u > v) [u, v] = [v, u];
        if (u === v) { answers.push(0); continue; }
        if (group[u] !== group[v]) { answers.push(-1); continue; }
        let cur = u, steps = 0;
        for (let k = levels - 1; k >= 0; k--) {
            const size = 1 << k;
            const landing = up[k][cur];
            // Jump only while it stops before v. One more jump then reaches v.
            if (landing < v) { cur = landing; steps += size; }
        }
        answers.push(steps + 1);
    }
    return answers;
}
