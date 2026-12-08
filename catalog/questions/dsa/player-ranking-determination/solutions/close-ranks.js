function countKnownRanks(n, winners, losers) {
    const beats = Array.from({length: n}, () => new Array(n).fill(false));
    for (let i = 0; i < winners.length; i++) beats[winners[i]][losers[i]] = true;
    for (let k = 0; k < n; k++)
        for (let i = 0; i < n; i++)
            if (beats[i][k])
                for (let j = 0; j < n; j++)
                    if (beats[k][j]) beats[i][j] = true;
    let count = 0;
    for (let p = 0; p < n; p++) {
        let linked = 0;
        for (let q = 0; q < n; q++)
            if (q !== p && (beats[p][q] || beats[q][p])) linked++;
        if (linked === n - 1) count++;
    }
    return count;
}
