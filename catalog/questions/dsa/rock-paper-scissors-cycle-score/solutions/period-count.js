function cycleScore(k, first, second) {
    const a = first.length, b = second.length;
    const period = (a / gcd(a, b)) * b;
    const cycle = tally(first, second, period);
    const leftover = tally(first, second, k % period);
    const full = Math.floor(k / period);
    return [full * cycle[0] + leftover[0], full * cycle[1] + leftover[1]];
}

function gcd(x, y) {
    return y === 0 ? x : gcd(y, x % y);
}

function tally(first, second, count) {
    const wins = [0, 0];
    for (let game = 0; game < count; game++) {
        const x = first[game % first.length];
        const y = second[game % second.length];
        if (x === y) continue;
        const firstBeats = (x === 'R' && y === 'S') || (x === 'S' && y === 'P') || (x === 'P' && y === 'R');
        wins[firstBeats ? 0 : 1]++;
    }
    return wins;
}
