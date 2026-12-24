/**
 * @param {number[]} nums
 * @param {number[][]} sequences
 * @return {boolean}
 */
function sequenceReconstruction(nums, sequences) {
    const n = nums.length;
    const seen = new Array(n + 1).fill(false);
    const arrows = [];  // one for each two neighbours inside a list: the first comes before the second
    for (const seq of sequences) {
        for (let j = 0; j < seq.length; j++) {
            seen[seq[j]] = true;
            if (j > 0) arrows.push([seq[j - 1], seq[j]]);
        }
    }
    // A value no list mentions is not needed, so a shorter sequence than nums exists.
    for (let value = 1; value <= n; value++) {
        if (!seen[value]) return false;
    }
    const after = Array.from({ length: n + 1 }, () => []);
    const indegree = new Array(n + 1).fill(0);
    for (const [a, b] of arrows) {
        after[a].push(b);
        indegree[b]++;
    }
    const placed = new Array(n + 1).fill(false);
    const order = [];
    for (let round = 0; round < n; round++) {
        // Look through every value still waiting for the ones with no arrow left into them.
        const waiting = [];
        for (let value = 1; value <= n; value++) {
            if (!placed[value]) waiting.push(value);
        }
        const free = waiting.filter((value) => indegree[value] === 0);
        if (free.length !== 1) return false;
        const v = free[0];
        placed[v] = true;
        order.push(v);
        for (const w of after[v]) indegree[w]--;
    }
    return true;
}
