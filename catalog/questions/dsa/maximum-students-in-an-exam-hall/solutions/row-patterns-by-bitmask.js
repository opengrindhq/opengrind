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
    // A row pattern has one bit for each student. It is usable only when no two students sit side by side:
    // move everyone one seat to the left, and nobody lands on a student.
    const patterns = [];
    for (let mask = 0; mask < full; mask++) {
        const moved = mask >> 1;
        const clash = mask & moved;
        if (clash === 0) patterns.push(mask);
    }
    // best[p] is the most students seated so far when the last row uses pattern p; -1 means unreachable.
    let best = new Array(full).fill(-1);
    best[0] = 0;
    for (let r = 0; r < m; r++) {
        const nxt = new Array(full).fill(-1);
        for (const cur of patterns) {
            const needsBroken = cur & ~good[r];
            if (needsBroken) continue;
            const count = countBits(cur);
            // The seats that must stay empty in the row in front: one to each side of every student.
            const blocked = (cur << 1) | (cur >> 1);
            const allowed = patterns.filter((prev) => best[prev] >= 0 && (prev & blocked) === 0);
            let ahead = 0;
            for (const prev of allowed) ahead = Math.max(ahead, best[prev]);
            nxt[cur] = ahead + count;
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
