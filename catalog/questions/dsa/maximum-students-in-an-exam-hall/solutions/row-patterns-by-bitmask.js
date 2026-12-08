/**
 * @param {string[][]} seats
 * @return {number}
 */
function maxStudents(seats) {
    const m = seats.length, n = seats[0].length;
    const full = 1 << n;
    const good = new Array(m).fill(0);
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            if (seats[r][c] === ".") good[r] |= 1 << c;
        }
    }
    // A row pattern is usable on its own only when no two students sit side by side.
    const patterns = [];
    for (let mask = 0; mask < full; mask++) {
        if ((mask & (mask >> 1)) === 0) patterns.push(mask);
    }
    // best[p] is the most students seated so far when the last row uses pattern p; -1 means unreachable.
    let best = new Array(full).fill(-1);
    best[0] = 0;
    for (let r = 0; r < m; r++) {
        const nxt = new Array(full).fill(-1);
        for (const cur of patterns) {
            if (cur & ~good[r]) continue;
            const count = countBits(cur);
            // The row in front blocks the diagonal seats, which are the shifted copies of cur.
            const blocked = (cur << 1) | (cur >> 1);
            for (const prev of patterns) {
                if (best[prev] < 0 || (prev & blocked)) continue;
                nxt[cur] = Math.max(nxt[cur], best[prev] + count);
            }
        }
        best = nxt;
    }
    return Math.max(...best);
}

function countBits(x) {
    let count = 0;
    while (x) {
        count += x & 1;
        x >>= 1;
    }
    return count;
}
