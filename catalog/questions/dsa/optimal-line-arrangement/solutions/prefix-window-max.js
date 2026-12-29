/**
 * @param {number[]} lengths
 * @param {number} k
 * @param {number} m
 * @return {number}
 */
function maxScore(lengths, k, m) {
    const n = lengths.length;
    // The row of words start..end-1 is offset[end] - offset[start] - 1 wide.
    const offset = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) offset[i + 1] = offset[i] + lengths[i] + 1;
    const best = new Array(n + 1).fill(0);  // best[i]: the best score for the first i words, the ones before word i
    const loose = new Array(n + 1).fill(0);  // starts of rows that score -1, highest best first
    const snug = new Array(n + 1).fill(0);  // starts of rows that score +1, highest best first
    let looseHead = 0, looseTail = 0, snugHead = 0, snugTail = 0;
    let firstFit = 0, lastSnug = -1, turning = 0;
    for (let end = 1; end <= n; end++) {
        const newest = end - 1;  // the row that holds only its last word
        const limit = offset[end] - 1 - k;  // a start with a smaller offset makes the row too wide
        while (offset[firstFit] < limit) firstFit++;
        while (lastSnug + 1 <= newest && offset[lastSnug + 1] <= limit + m) lastSnug++;

        while (looseTail > looseHead && best[loose[looseTail - 1]] <= best[newest]) {
            looseTail--;  // no higher, and it stops being loose sooner
        }
        loose[looseTail++] = newest;
        const firstLoose = Math.max(firstFit, lastSnug + 1);
        while (looseTail > looseHead && loose[looseHead] < firstLoose) looseHead++;

        while (turning <= lastSnug) {
            while (snugTail > snugHead && best[snug[snugTail - 1]] <= best[turning]) {
                snugTail--;  // no higher, and it gets too wide sooner
            }
            snug[snugTail++] = turning;
            turning++;
        }
        while (snugTail > snugHead && snug[snugHead] < firstFit) snugHead++;

        const fromLoose = looseTail > looseHead ? best[loose[looseHead]] - 1 : -Infinity;
        const fromSnug = snugTail > snugHead ? best[snug[snugHead]] + 1 : -Infinity;
        best[end] = Math.max(fromLoose, fromSnug);
    }
    return best[n];
}
