function stoneMoves(stones) {
    const n = stones.length;

    // Most moves: play the slow game twice, always lifting from the same end.
    let most = 0;
    for (const side of ["left", "right"]) {
        let line = [...stones].sort((a, b) => a - b);
        let moves = 0;
        while (true) {
            const stay = side === "left" ? line.slice(1) : line.slice(0, -1);
            const taken = new Set(stay);
            const free = [];
            for (let spot = stay[0]; spot < stay[stay.length - 1]; spot++) {
                if (!taken.has(spot)) free.push(spot);
            }
            if (free.length === 0) break;
            // The spot nearest the end we lifted from uses up only one free spot.
            const lands = side === "left" ? free[0] : free[free.length - 1];
            line = [...stay, lands].sort((a, b) => a - b);
            moves++;
        }
        most = Math.max(most, moves);
    }

    // Fewest moves: try the n spots that begin at each stone, counting the stones inside.
    const s = [...stones].sort((a, b) => a - b);
    let least = n;
    for (const start of s) {
        const end = start + n - 1;
        const inside = s.filter((p) => start <= p && p <= end);
        let needed = n - inside.length;
        if (needed === 1 && inside[inside.length - 1] - inside[0] === n - 2) {
            needed = 2; // the only empty spot is at the end, where one stone alone can't land
        }
        least = Math.min(least, needed);
    }
    return [least, most];
}
