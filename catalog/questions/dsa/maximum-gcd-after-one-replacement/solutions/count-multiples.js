function gcd(x, y) {
    while (y !== 0) {
        const r = x % y;
        x = y;
        y = r;
    }
    return x;
}

function maxGcdAfterReplace(arrays, bounds) {
    const answers = [];
    for (let t = 0; t < arrays.length; t++) {
        const a = arrays[t];
        const m = bounds[t];
        const n = a.length;
        if (n === 1) {
            answers.push(Math.max(a[0], m));
            continue;
        }
        let whole = 0, hi = 0;
        for (const x of a) {
            whole = gcd(whole, x);
            hi = Math.max(hi, x);
        }
        const freq = new Array(hi + 1).fill(0);
        for (const x of a) freq[x]++;
        const top = Math.min(m, hi);
        const need = n - 1;
        let best = whole;
        for (let d = top; d > whole; d--) {
            let hits = 0;
            for (let k = d; k <= hi; k += d) hits += freq[k];
            if (hits >= need) {
                best = d;
                break;
            }
        }
        answers.push(best);
    }
    return answers;
}
