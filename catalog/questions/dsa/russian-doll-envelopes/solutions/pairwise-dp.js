/**
 * @param {number[][]} envelopes
 * @return {number}
 */
function maxEnvelopes(envelopes) {
    const ordered = [...envelopes].sort((a, b) => a[0] - b[0] || b[1] - a[1]);
    const n = ordered.length;
    // best[i] is the size of the largest nest whose outermost envelope is ordered[i].
    const best = new Array(n).fill(0);
    let answer = 0;
    for (let i = 0; i < n; i++) {
        const [w, h] = ordered[i];
        let inside = 0; // the largest nest that fits inside this envelope
        for (let j = 0; j < i; j++) {
            if (ordered[j][0] < w && ordered[j][1] < h) {
                inside = Math.max(inside, best[j]);
            }
        }
        best[i] = inside + 1;
        answer = Math.max(answer, best[i]);
    }
    return answer;
}
