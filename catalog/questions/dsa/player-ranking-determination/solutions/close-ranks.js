function countKnownRanks(n, winners, losers) {
    const others = n - 1;
    const beats = Array.from({ length: n }, () => new Array(n).fill(false));
    for (let m = 0; m < winners.length; m++) {
        beats[winners[m]][losers[m]] = true;
    }
    // Each player takes a turn as the middle of a chain: everyone who beats mid also beats everyone mid beats.
    for (let mid = 0; mid < n; mid++) {
        const beatMid = [];
        const midBeats = [];
        for (let q = 0; q < n; q++) {
            if (beats[q][mid]) beatMid.push(q);
            if (beats[mid][q]) midBeats.push(q);
        }
        for (const i of beatMid) {
            for (const j of midBeats) {
                beats[i][j] = true;
            }
        }
    }
    let count = 0;
    for (let p = 0; p < n; p++) {
        const ahead = [];
        const behind = [];
        for (let q = 0; q < n; q++) {
            if (beats[q][p]) ahead.push(q);
            if (beats[p][q]) behind.push(q);
        }
        const linked = ahead.length + behind.length;
        if (linked === others) count++;
    }
    return count;
}
