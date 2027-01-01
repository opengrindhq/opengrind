/**
 * @param {number[]} colors
 * @param {number[][]} queries
 * @return {number[]}
 */
function numberOfAlternatingGroups(colors, queries) {
    const n = colors.length;
    const col = colors.slice();
    // cut[p] is 1 when tile p and the tile after it have the same colour.
    const cut = col.map((color, p) => (color === col[(p + 1) % n] ? 1 : 0));
    let m = cut.reduce((sum, c) => sum + c, 0); // number of cuts
    const kept = new Array(n + 1).fill(0); // kept[length] is how many stretches have that many tiles
    for (let p = 0; p < n; p++) {
        if (!cut[p]) continue;
        let length = 1; // walk back from this cut to the one before; a single cut finds itself after n tiles
        while (!cut[(p - length + n) % n]) length++;
        kept[length]++;
    }

    const answers = [];
    for (const q of queries) {
        if (q[0] === 1) {
            const size = q[1];
            if (m === 0) {
                answers.push(n); // no cuts: every starting tile begins an alternating group
            } else {
                let stretchesLong = 0, tilesLong = 0;
                for (let length = size; length <= n; length++) {
                    stretchesLong += kept[length];
                    tilesLong += length * kept[length];
                }
                const tail = size - 1; // the last tiles of a stretch, too close to its end to start a group
                const count = tilesLong - tail * stretchesLong;
                answers.push(count);
            }
        } else {
            const idx = q[1], color = q[2];
            col[idx] = color;
            const touched = [(idx - 1 + n) % n, idx];
            for (const p of touched) {
                const now = col[p] === col[(p + 1) % n] ? 1 : 0;
                if (now === cut[p]) continue;
                const others = m - cut[p];
                cut[p] = now;
                const sign = now === 1 ? 1 : -1;
                m += sign;
                if (others === 0) { // the only cut comes or goes: one stretch covers the ring
                    kept[n] += sign;
                    continue;
                }
                let a = (p - 1 + n) % n; // the nearest cut behind
                while (!cut[a]) a = (a - 1 + n) % n;
                let b = (p + 1) % n; // the nearest cut ahead
                while (!cut[b]) b = (b + 1) % n;
                const left = (p - a + n) % n, right = (b - p + n) % n;
                const whole = left + right;
                kept[whole] -= sign;
                kept[left] += sign;
                kept[right] += sign;
            }
        }
    }
    return answers;
}
