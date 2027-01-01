/**
 * @param {number[]} colors
 * @param {number[][]} queries
 * @return {number[]}
 */
function numberOfAlternatingGroups(colors, queries) {
    const n = colors.length;
    const col = colors.slice();
    const cut = new Array(n);
    for (let p = 0; p < n; p++) cut[p] = col[p] === col[(p + 1) % n];
    const cutTree = new Array(n + 1).fill(0);
    const stretchTree = new Array(n + 1).fill(0);
    const tileTree = new Array(n + 1).fill(0);
    let top = 1;
    while (top * 2 <= n) top *= 2;
    let m = 0;

    const cutAdd = (p, d) => {
        for (let i = p + 1; i <= n; i += i & -i) cutTree[i] += d;
    };
    const cutPrefix = (p) => {
        let s = 0;
        for (let i = p; i > 0; i -= i & -i) s += cutTree[i];
        return s;
    };
    const cutKth = (k) => {
        let pos = 0;
        for (let bit = top; bit > 0; bit >>= 1) {
            if (pos + bit <= n && cutTree[pos + bit] < k) {
                pos += bit;
                k -= cutTree[pos];
            }
        }
        return pos;
    };
    const arcAdd = (length, sign) => {
        const tiles = sign * length;
        for (let i = length; i <= n; i += i & -i) {
            stretchTree[i] += sign;
            tileTree[i] += tiles;
        }
    };
    const arcPrefix = (length) => {
        let stretches = 0, tiles = 0;
        for (let i = length; i > 0; i -= i & -i) {
            stretches += stretchTree[i];
            tiles += tileTree[i];
        }
        return [stretches, tiles];
    };
    const dist = (a, b) => {
        const d = ((b - a) % n + n) % n;
        return d !== 0 ? d : n;
    };
    const insertCut = (p) => {
        if (m === 0) {
            arcAdd(n, 1);
        } else {
            const k = cutPrefix(p);
            const a = k > 0 ? cutKth(k) : cutKth(m);
            const k2 = cutPrefix(p + 1);
            const b = k2 < m ? cutKth(k2 + 1) : cutKth(1);
            arcAdd(dist(a, b), -1);
            arcAdd(dist(a, p), 1);
            arcAdd(dist(p, b), 1);
        }
        cutAdd(p, 1);
        m++;
    };
    const removeCut = (p) => {
        cutAdd(p, -1);
        m--;
        if (m === 0) {
            arcAdd(n, -1);
            return;
        }
        const k = cutPrefix(p);
        const a = k > 0 ? cutKth(k) : cutKth(m);
        const k2 = cutPrefix(p + 1);
        const b = k2 < m ? cutKth(k2 + 1) : cutKth(1);
        arcAdd(dist(a, p), -1);
        arcAdd(dist(p, b), -1);
        arcAdd(dist(a, b), 1);
    };

    for (let p = 0; p < n; p++) {
        if (cut[p]) insertCut(p);
    }

    const answers = [];
    for (const q of queries) {
        if (q[0] === 1) {
            const size = q[1];
            if (m === 0) {
                answers.push(n);
            } else {
                const tail = size - 1;
                const [stretchesShort, tilesShort] = arcPrefix(tail);
                const stretchesLong = m - stretchesShort;
                const tilesLong = n - tilesShort;
                const count = tilesLong - tail * stretchesLong;
                answers.push(count);
            }
        } else {
            const idx = q[1], color = q[2];
            if (col[idx] !== color) {
                col[idx] = color;
                for (const p of [(idx - 1 + n) % n, idx]) {
                    const now = col[p] === col[(p + 1) % n];
                    if (now !== cut[p]) {
                        cut[p] = now;
                        if (now) {
                            insertCut(p);
                        } else {
                            removeCut(p);
                        }
                    }
                }
            }
        }
    }
    return answers;
}
