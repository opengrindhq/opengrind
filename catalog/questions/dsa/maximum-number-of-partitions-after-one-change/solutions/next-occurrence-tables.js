/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function maxPartitionsAfterOperations(s, k) {
    const n = s.length;
    const nxt = new Array(n + 1);
    nxt[n] = new Array(26).fill(n);
    for (let i = n - 1; i >= 0; i--) {
        const row = nxt[i + 1].slice();
        row[s.charCodeAt(i) - 97] = i;
        nxt[i] = row;
    }
    const fresh = new Array(n + 1).fill(0);
    for (let i = n - 1; i >= 0; i--) {
        const vals = nxt[i].slice().sort((u, v) => u - v);
        const cut = k < 26 ? vals[k] : n;
        fresh[i] = cut < n ? 1 + fresh[cut] : 1;
    }
    let best = fresh[0];
    let mask = 0, size = 0, cnt = 0;
    for (let p = 0; p < n; p++) {
        const row = nxt[p + 1];
        const vals = [];
        for (let c = 0; c < 26; c++) {
            if (!((mask >> c) & 1)) vals.push(row[c]);
        }
        vals.sort((u, v) => u - v);
        const m = k - size;
        const a = m === 0 ? p : (m - 1 < vals.length ? vals[m - 1] : n);
        const f = m < vals.length ? vals[m] : n;
        for (let x = 0; x < 26; x++) {
            let e;
            if ((mask >> x) & 1) e = f;
            else if (a < n && a < row[x]) e = a;
            else e = f;
            let total;
            if (e === p) {
                const others = [];
                for (let c = 0; c < 26; c++) {
                    if (c !== x) others.push(row[c]);
                }
                others.sort((u, v) => u - v);
                const e2 = k - 1 < others.length ? others[k - 1] : n;
                total = cnt + 2 + (e2 < n ? fresh[e2] : 0);
            } else if (e < n) {
                total = cnt + 1 + fresh[e];
            } else {
                total = cnt + 1;
            }
            if (total > best) best = total;
        }
        const c = s.charCodeAt(p) - 97;
        if ((mask >> c) & 1) {
            // letter already in the open piece
        } else if (size === k) {
            cnt++;
            mask = 1 << c;
            size = 1;
        } else {
            mask |= 1 << c;
            size++;
        }
    }
    return best;
}
