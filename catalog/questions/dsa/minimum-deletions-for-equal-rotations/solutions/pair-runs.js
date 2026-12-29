function minDeletions(s) {
    const n = s.length;
    const count = new Array(10).fill(0);
    for (const c of s) count[Number(c)]++;
    let digits = "";
    for (let d = 0; d < 10; d++) if (count[d] > 0) digits += d;
    let best = Math.max(...count); // one digit, repeated
    for (let a = 0; a < digits.length; a++) {
        for (let b = a + 1; b < digits.length; b++) {
            const x = digits[a];
            const y = digits[b];
            let turns = 0;
            let last = "";
            for (let i = 0; i < n; i++) {
                const c = s[i];
                if (c !== x && c !== y) continue;
                if (c !== last) { // the other digit: it takes its turn
                    turns++;
                    last = c;
                }
            }
            const even = turns - turns % 2; // an odd length fails, so drop one
            best = Math.max(best, even);
        }
    }
    const fewest = n - best;
    return fewest;
}
