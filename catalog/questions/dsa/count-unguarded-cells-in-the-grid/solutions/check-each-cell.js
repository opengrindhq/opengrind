function countUnguarded(m, n, guards, walls) {
    // A cell is kept as one number: row * n + column.
    const guardSet = new Set(guards.map(([r, c]) => r * n + c));
    const wallSet = new Set(walls.map(([r, c]) => r * n + c));
    const dr = [1, -1, 0, 0];
    const dc = [0, 0, 1, -1];
    let count = 0;
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            const stops = []; // where each look from this cell ended
            if (guardSet.has(r * n + c) || wallSet.has(r * n + c)) continue;
            let guarded = false;
            for (let d = 0; d < 4 && !guarded; d++) {
                let rr = r + dr[d];
                let cc = c + dc[d];
                while (rr >= 0 && rr < m && cc >= 0 && cc < n
                        && !wallSet.has(rr * n + cc) && !guardSet.has(rr * n + cc)) {
                    rr += dr[d];
                    cc += dc[d];
                }
                stops.push([rr, cc]);
                const inside = rr >= 0 && rr < m && cc >= 0 && cc < n;
                if (inside && guardSet.has(rr * n + cc)) guarded = true;
            }
            if (!guarded) count++;
        }
    }
    return count;
}
