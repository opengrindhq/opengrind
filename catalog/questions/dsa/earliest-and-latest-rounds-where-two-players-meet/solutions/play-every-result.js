/**
 * @param {number} n
 * @param {number} firstPlayer
 * @param {number} secondPlayer
 * @return {number[]}
 */
function earliestAndLatest(n, firstPlayer, secondPlayer) {
    const ours = [firstPlayer, secondPlayer];

    // The earliest and latest round our two can meet, from this row of players on.
    const play = (row, roundNumber) => {
        const size = row.length;
        if (row.indexOf(firstPlayer) + row.indexOf(secondPlayer) === size - 1) return [roundNumber, roundNumber];
        const sure = size % 2 === 1 ? [row[(size - 1) / 2]] : []; // players who go on whatever happens
        const openGames = []; // games between two other players
        for (let i = 0; i < Math.floor(size / 2); i++) {
            const front = row[i], back = row[size - 1 - i];
            if (ours.includes(front)) sure.push(front);
            else if (ours.includes(back)) sure.push(back);
            else openGames.push([front, back]);
        }
        let early = n, late = 0;
        // Each number below 2 ** openGames.length picks one winner from each open game, one binary digit a game.
        for (let mix = 0; mix < 2 ** openGames.length; mix++) {
            const picked = openGames.map((game, k) => game[(mix >> k) & 1]);
            const nextRow = [...sure, ...picked].sort((a, b) => a - b);
            const [soonest, last] = play(nextRow, roundNumber + 1);
            early = Math.min(early, soonest);
            late = Math.max(late, last);
        }
        return [early, late];
    };

    return play(Array.from({ length: n }, (_, i) => i + 1), 1);
}
