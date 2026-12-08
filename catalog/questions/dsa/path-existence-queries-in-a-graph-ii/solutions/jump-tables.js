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
    const far = new Array(n);
    let j = 0;
    for (let i = 0; i < n; i++) {
        if (j < i) j = i;
        while (j + 1 < n && nums[j + 1] - nums[i] <= maxDiff) j++;
        far[i] = j;
    }
    const up = [far];
    for (let k = 1; k < levels; k++) {
        const prev = up[k - 1];
        up.push(prev.map((p) => prev[p]));
    }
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
            if (up[k][cur] < v) { cur = up[k][cur]; steps += 1 << k; }
        }
        answers.push(steps + 1);
    }
    return answers;
}
