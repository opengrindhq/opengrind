function largestWindowString(s) {
    const n = s.length;
    const memo = new Map();
    const best = (l, r) => {
        if (l > r) return "";
        const key = l * (n + 1) + r;
        if (memo.has(key)) return memo.get(key);
        let top = s[l];
        for (let i = l; i <= r; i++) if (s[i] > top) top = s[i];
        let result = "";
        for (let i = l; i <= r; i++) {
            if (s[i] !== top) continue;
            const right = best(i + 1, r);
            const left = best(l, i - 1);
            const candidate = s[i] + (right > left ? right : left);
            if (candidate > result) result = candidate;
        }
        memo.set(key, result);
        return result;
    };
    return best(0, n - 1);
}
