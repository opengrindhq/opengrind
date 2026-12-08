/**
 * @param {number[][]} richer
 * @param {number[]} quiet
 * @return {number[]}
 */
function loudAndRich(richer, quiet) {
    const n = quiet.length;
    const below = Array.from({ length: n }, () => []);
    const waiting = new Array(n).fill(0);
    for (const [a, b] of richer) {
        below[a].push(b);
        waiting[b]++;
    }
    const answer = Array.from({ length: n }, (_, i) => i);
    // A person is ready once every richer person above them has been processed.
    const ready = [];
    for (let i = 0; i < n; i++) {
        if (waiting[i] === 0) ready.push(i);
    }
    for (let head = 0; head < ready.length; head++) {
        const a = ready[head];
        for (const b of below[a]) {
            if (quiet[answer[a]] < quiet[answer[b]]) answer[b] = answer[a];
            if (--waiting[b] === 0) ready.push(b);
        }
    }
    return answer;
}
