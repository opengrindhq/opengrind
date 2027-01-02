/**
 * @param {number[]} receiver
 * @param {number} k
 * @return {number}
 */
function getMaxFunctionValue(receiver, k) {
    const n = receiver.length;
    const holders = k + 1;
    let jump = receiver.slice();
    let span = Array.from({length: n}, (_, v) => v);
    let pos = Array.from({length: n}, (_, v) => v);
    const score = new Array(n).fill(0);
    for (let bit = 0; Math.floor(holders / 2 ** bit) > 0; bit++) {
        const digit = Math.floor(holders / 2 ** bit) % 2;
        if (digit === 1) {
            for (let s = 0; s < n; s++) {
                score[s] += span[pos[s]];
                pos[s] = jump[pos[s]];
            }
        }
        if (Math.floor(holders / 2 ** (bit + 1)) > 0) {
            const nextSpan = new Array(n);
            const nextJump = new Array(n);
            for (let u = 0; u < n; u++) {
                nextSpan[u] = span[u] + span[jump[u]];
                nextJump[u] = jump[jump[u]];
            }
            span = nextSpan;
            jump = nextJump;
        }
    }
    return score.reduce((best, s) => Math.max(best, s), 0);
}
