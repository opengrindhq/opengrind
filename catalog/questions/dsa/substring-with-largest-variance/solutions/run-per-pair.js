/**
 * @param {string} s
 * @return {number}
 */
function largestVariance(s) {
    let best = 0;
    for (let a = 0; a < 26; a++) {
        for (let b = 0; b < 26; b++) {
            if (a === b) continue;
            const ca = String.fromCharCode(97 + a);
            const cb = String.fromCharCode(97 + b);
            let run = 0;       // best total of a run ending here: a counts +1, b counts -1
            let withB = 0;     // the same, but only for runs that contain a b
            let seenB = false;
            for (const c of s) {
                if (c !== ca && c !== cb) continue;
                const before = Math.max(run, 0);  // a run below zero is dropped, so it brings 0
                if (c === cb) {
                    run = before - 1;
                    withB = run;
                    seenB = true;
                } else {
                    run = before + 1;
                    if (seenB) withB++;
                }
                if (seenB && withB > best) best = withB;
            }
        }
    }
    return best;
}
