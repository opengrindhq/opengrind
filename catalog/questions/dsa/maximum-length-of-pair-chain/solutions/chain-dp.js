/**
 * @param {number[][]} pairs
 * @return {number}
 */
function findLongestChain(pairs) {
    const ordered = [...pairs].sort((x, y) => x[1] - y[1]);
    // best[i]: the most pairs in a chain whose last pair is ordered[i].
    const best = new Array(ordered.length).fill(0);
    let longest = 0;
    for (let i = 0; i < ordered.length; i++) {
        const left = ordered[i][0];
        let before = 0;  // the longest chain that ends before this pair starts
        for (let j = 0; j < i; j++) {
            if (ordered[j][1] < left) before = Math.max(before, best[j]);
        }
        best[i] = before + 1;
        longest = Math.max(longest, best[i]);
    }
    return longest;
}
