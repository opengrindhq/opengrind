/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function maxDistance(s, k) {
    let x = 0, y = 0;
    let best = 0;
    for (let i = 0; i < s.length; i++) {
        const move = s[i];
        if (move === 'N') y++;
        else if (move === 'S') y--;
        else if (move === 'E') x++;
        else x--;
        // Each change adds at most 2 to the distance, and only as many changes as there are moves.
        best = Math.max(best, Math.min(i + 1, Math.abs(x) + Math.abs(y) + 2 * k));
    }
    return best;
}
