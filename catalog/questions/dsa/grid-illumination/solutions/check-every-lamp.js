function gridIllumination(n, lamps, queries) {
    // Keyed by position, so a lamp listed twice is one lamp.
    let active = [...new Map(lamps.map(([r, c]) => [`${r},${c}`, [r, c]])).values()];
    const answer = [];
    for (const [r, c] of queries) {
        let lit = 0;
        for (const [lr, lc] of active) {
            if (lr === r || lc === c || lr - lc === r - c || lr + lc === r + c) {
                lit = 1;
                break;
            }
        }
        answer.push(lit);
        // Keep only the lamps more than one step away from the query cell.
        active = active.filter((lamp) => Math.abs(lamp[0] - r) > 1 || Math.abs(lamp[1] - c) > 1);
    }
    return answer;
}
