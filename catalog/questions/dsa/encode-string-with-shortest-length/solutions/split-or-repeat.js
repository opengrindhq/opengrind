function encodeString(s) {
    const n = s.length;
    const memo = new Map();
    function best(i, j) {
        const key = i * (n + 1) + j;
        if (memo.has(key)) return memo.get(key);
        const sub = s.slice(i, j);
        let result = sub;
        for (let k = i + 1; k < j; k++) {
            const cand = best(i, k) + best(k, j);
            if (cand.length < result.length) result = cand;
        }
        const length = j - i;
        const p = (sub + sub).indexOf(sub, 1);
        if (p < length) {
            const cand = `${length / p}[${best(i, i + p)}]`;
            if (cand.length < result.length) result = cand;
        }
        memo.set(key, result);
        return result;
    }
    return best(0, n);
}
