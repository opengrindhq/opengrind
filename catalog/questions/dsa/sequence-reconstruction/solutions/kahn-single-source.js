/**
 * @param {number[]} nums
 * @param {number[][]} sequences
 * @return {boolean}
 */
function sequenceReconstruction(nums, sequences) {
    const n = nums.length;
    const after = Array.from({ length: n + 1 }, () => []);
    const indegree = new Array(n + 1).fill(0);
    const seen = new Array(n + 1).fill(false);
    for (const seq of sequences) {
        for (let i = 0; i < seq.length; i++) {
            seen[seq[i]] = true;
            if (i > 0) {
                after[seq[i - 1]].push(seq[i]);
                indegree[seq[i]]++;
            }
        }
    }
    // A value no list mentions is not needed, so a shorter sequence than nums exists.
    for (let v = 1; v <= n; v++) {
        if (!seen[v]) return false;
    }
    const queue = [];
    for (let v = 1; v <= n; v++) {
        if (indegree[v] === 0) queue.push(v);
    }
    let head = 0;
    while (head < queue.length) {
        // Two values free at once could go in either order: two shortest sequences.
        if (queue.length - head > 1) return false;
        const v = queue[head++];
        for (const w of after[v]) {
            if (--indegree[w] === 0) queue.push(w);
        }
    }
    return head === n;
}
