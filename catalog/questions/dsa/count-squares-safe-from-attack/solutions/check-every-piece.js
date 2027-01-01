function countSafeSquares(n, knights, rooks, bishops, queens) {
    const pieces = [];
    const occupied = new Uint8Array(n * n);
    for (const [kind, group] of [["N", knights], ["R", rooks], ["B", bishops], ["Q", queens]]) {
        for (const [pr, pc] of group) {
            pieces.push([pr, pc, kind]);
            occupied[pr * n + pc] = 1;
        }
    }
    let count = 0;
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < n; c++) {
            if (occupied[r * n + c]) continue;
            const attackers = [];
            for (const [pr, pc, kind] of pieces) {
                const down = r - pr, across = c - pc;
                if (kind === "N") {
                    if (Math.abs(down * across) === 2) attackers.push([pr, pc]);
                    continue;
                }
                const straight = down === 0 || across === 0;
                const diagonal = Math.abs(down) === Math.abs(across);
                if (!((straight && kind !== "B") || (diagonal && kind !== "R"))) continue;
                // One step from the piece towards the square. Any piece met before the square blocks the attack.
                const dr = Math.sign(down), dc = Math.sign(across);
                let nr = pr + dr, nc = pc + dc;
                while ((nr !== r || nc !== c) && !occupied[nr * n + nc]) {
                    nr += dr;
                    nc += dc;
                }
                if (nr === r && nc === c) attackers.push([pr, pc]);
            }
            if (attackers.length === 0) count++;
        }
    }
    return count;
}
