function minDeletions(s) {
    const n = s.length;
    let best = 0;
    const count = new Array(10).fill(0);
    for (let i = 0; i < n; i++) count[s.charCodeAt(i) - 48]++;
    for (let d = 0; d < 10; d++) best = Math.max(best, count[d]);
    for (let x = 0; x < 10; x++) {
        for (let y = x + 1; y < 10; y++) {
            let runs = 0;
            let last = -1;
            for (let i = 0; i < n; i++) {
                const d = s.charCodeAt(i) - 48;
                if ((d === x || d === y) && d !== last) {
                    runs++;
                    last = d;
                }
            }
            best = Math.max(best, runs - runs % 2);
        }
    }
    return n - best;
}
