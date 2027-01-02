/**
 * @param {string} s
 * @return {number}
 */
function countWinningSequences(s) {
    const MOD = 1000000007;
    const code = { F: 0, W: 1, E: 2 };  // each move beats the one before it, going round
    const gain = (bob, alice) => {
        const d = (bob - alice + 3) % 3;
        return d === 1 ? 1 : (d === 2 ? -1 : 0);
    };
    // How many ways to play rounds i, i + 1, ... end with Bob ahead.
    const play = (i, last, lead) => {
        if (i === s.length) return lead > 0 ? 1 : 0;
        let wins = 0;
        for (let move = 0; move < 3; move++) {
            if (move !== last) wins += play(i + 1, move, lead + gain(move, code[s[i]]));
        }
        return wins % MOD;
    };
    return play(0, -1, 0);
}
