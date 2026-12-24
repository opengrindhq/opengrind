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
    const queue = [];
    for (let value = 1; value <= n; value++) {
        if (indegree[value] === 0) queue.push(value);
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
