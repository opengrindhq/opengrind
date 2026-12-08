function findSubarray(arr) {
    const n = arr.length;
    let size = 1;
    while (size < n) size *= 2;
    const NEG = -1e15;
    const t = new Array(2 * size).fill(NEG);
    const d = new Array(2 * size).fill(0);

    function build(p) {
        while (p > 1) {
            p >>= 1;
            t[p] = Math.max(t[2 * p], t[2 * p + 1]) + d[p];
        }
    }

    function addRange(lo, hi, v) {
        let l = lo + size, r = hi + size + 1;
        const l0 = l, r0 = r - 1;
        while (l < r) {
            if (l & 1) { t[l] += v; d[l] += v; l++; }
            if (r & 1) { r--; t[r] += v; d[r] += v; }
            l >>= 1;
            r >>= 1;
        }
        build(l0);
        build(r0);
    }

    const maxS = [], minS = [];
    for (let r = 0; r < n; r++) {
        const v = arr[r];
        t[size + r] = r;
        build(size + r);
        let end = r - 1, start = r;
        while (maxS.length && maxS[maxS.length - 1][0] < v) {
            const [w, s] = maxS.pop();
            addRange(s, end, v - w);
            end = s - 1;
            start = s;
        }
        maxS.push([v, start]);
        end = r - 1;
        start = r;
        while (minS.length && minS[minS.length - 1][0] > v) {
            const [w, s] = minS.pop();
            addRange(s, end, w - v);
            end = s - 1;
            start = s;
        }
        minS.push([v, start]);
        if (t[1] > r + 1) {
            let mx = v, mn = v;
            for (let l = r; l >= 0; l--) {
                mx = Math.max(mx, arr[l]);
                mn = Math.min(mn, arr[l]);
                if (mx - mn > r - l + 1) return [l + 1, r + 1];
            }
        }
    }
    return [-1, -1];
}
