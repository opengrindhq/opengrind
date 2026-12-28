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
    const answer = Array.from({ length: n }, (_, i) => i); // the quietest person found so far
    // A person is ready once every richer person above them has been processed.
    const ready = [];
    for (let i = 0; i < n; i++) {
        if (waiting[i] === 0) ready.push(i);
    }
    for (let head = 0; head < ready.length; head++) {
        const a = ready[head];
        const name = answer[a]; // final, since everyone above a has been processed
        for (const b of below[a]) {
            const held = answer[b];
            if (quiet[name] < quiet[held]) answer[b] = name;
            if (--waiting[b] === 0) ready.push(b);
        }
    }
    return answer;
}
