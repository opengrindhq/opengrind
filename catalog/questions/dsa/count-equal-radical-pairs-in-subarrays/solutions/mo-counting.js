function radical(x) {
    let r = 1;
    for (let p = 2; p * p <= x; p++) {
        if (x % p === 0) {
            r *= p;
            while (x % p === 0) x /= p;
        }
    }
    return x > 1 ? r * x : r;
}

function countPairs(a, left, right) {
    const n = a.length, q = left.length;
    const ids = new Map();
    const key = new Array(n);
    for (let i = 0; i < n; i++) {
        const r = radical(a[i]);
        if (!ids.has(r)) ids.set(r, ids.size);
        key[i] = ids.get(r);
    }
    const block = Math.max(1, Math.floor(Math.sqrt(n)));
    const order = Array.from({length: q}, (_, i) => i);
    order.sort((x, y) => {
        const bx = Math.floor(left[x] / block), by = Math.floor(left[y] / block);
        if (bx !== by) return bx - by;
        return bx % 2 === 0 ? right[x] - right[y] : right[y] - right[x];
    });
    const cnt = new Array(ids.size).fill(0);
    const ans = new Array(q).fill(0);
    let cur = 0, cl = 0, cr = -1;
    for (const idx of order) {
        const l = left[idx], r = right[idx];
        while (cr < r) { cr++; cur += cnt[key[cr]]; cnt[key[cr]]++; }
        while (cl > l) { cl--; cur += cnt[key[cl]]; cnt[key[cl]]++; }
        while (cr > r) { cnt[key[cr]]--; cur -= cnt[key[cr]]; cr--; }
        while (cl < l) { cnt[key[cl]]--; cur -= cnt[key[cl]]; cl++; }
        ans[idx] = cur;
    }
    return ans;
}
