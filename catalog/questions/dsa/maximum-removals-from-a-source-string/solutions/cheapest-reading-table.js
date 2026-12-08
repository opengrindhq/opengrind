/**
 * @param {string} source
 * @param {string} pattern
 * @param {number[]} targetIndices
 * @return {number}
 */
function maxRemovals(source, pattern, targetIndices) {
    const INF = 1000000000;
    const n = source.length;
    const allowed = new Array(n).fill(0);
    for (const i of targetIndices) {
        allowed[i] = 1;
    }
    // best[k]: fewest allowed indexes used to read the first k characters of the pattern, from the source so far.
    let best = new Array(n + 1).fill(0);
    for (const ch of pattern) {
        // Reading this character at index i costs one more when i is an allowed index.
        const next = new Array(n + 1).fill(INF);
        for (let i = 0; i < n; i++) {
            const step = (source[i] === ch && best[i] < INF) ? best[i] + allowed[i] : INF;
            next[i + 1] = Math.min(next[i], step);
        }
        best = next;
    }
    return targetIndices.length - best[n];
}
