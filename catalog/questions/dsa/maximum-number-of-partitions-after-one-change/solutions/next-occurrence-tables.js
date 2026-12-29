/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function maxPartitionsAfterOperations(s, k) {
    const n = s.length;
    // nxt[i][c]: first index >= i holding letter c, or n when there is none
    const nxt = new Array(n + 1);
    nxt[n] = new Array(26).fill(n);
    for (let i = n - 1; i >= 0; i--) {
        const row = nxt[i + 1].slice();
        row[s.charCodeAt(i) - 97] = i;
        nxt[i] = row;
    }
    // fresh[start]: pieces in s from start on, when a piece starts there and nothing changes
    const fresh = new Array(n + 1).fill(0);
    for (let start = n - 1; start >= 0; start--) {
        const cut = k < 26 ? nxt[start].slice().sort((u, v) => u - v)[k] : n;
        fresh[start] = 1 + fresh[cut];
    }
    let best = fresh[0];
    // The open piece just before position p: its letters, how many there are, and the pieces done before it.
    let mask = 0, size = 0, done = 0;
    for (let p = 0; p < n; p++) {
        const ahead = nxt[p + 1];
        const absent = [];
        for (let c = 0; c < 26; c++) {
            if (!((mask >> c) & 1)) absent.push(ahead[c]);
        }
        absent.sort((u, v) => u - v);
        absent.push(n);
        const late = absent[k - size]; // the cut when the changed letter takes no extra place
        let early, later, before;
        if (size < k) {
            // A new letter takes one place, so the cut comes one new letter sooner.
            early = absent[k - size - 1];
            later = late;
            before = done;
        } else {
            // No place is left: a letter the open piece lacks starts the next piece at p.
            const nearest = ahead.slice().sort((u, v) => u - v);
            nearest.push(n);
            early = nearest[k - 1];
            later = nearest[k];
            before = done + 1;
        }
        const joins = done + 1 + fresh[late];
        const splits = before + 1 + fresh[early];
        const slower = before + 1 + fresh[later];
        for (let x = 0; x < 26; x++) {
            // x is held already, or is new up to the cut, or comes again before it.
            const total = (mask >> x) & 1 ? joins : early < ahead[x] ? splits : slower;
            best = Math.max(best, total);
        }
        const c = s.charCodeAt(p) - 97;
        if ((mask >> c) & 1) continue;
        if (size === k) {
            done++;
            mask = 0;
            size = 0;
        }
        mask |= 1 << c;
        size++;
    }
    return best;
}
