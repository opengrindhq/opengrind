function splitLoopMax(strings) {
    const rev = (s) => s.split('').reverse().join('');
    const largerForm = (s) => { const r = rev(s); return s >= r ? s : r; };
    let best = '';
    const n = strings.length;
    for (const seq of [strings, strings.slice().reverse()]) {
        const pieces = seq.map(largerForm);
        for (let i = 0; i < n; i++) {
            let middle = '';
            for (let k = 1; k < n; k++) middle += pieces[(i + k) % n];
            let top = '';  // the largest line with the cut in piece i
            for (const t of [seq[i], rev(seq[i])]) {
                for (let j = 0; j <= t.length; j++) {
                    const cand = t.slice(j) + middle + t.slice(0, j);
                    if (cand > top) top = cand;
                }
            }
            if (top > best) best = top;
        }
    }
    return best;
}
