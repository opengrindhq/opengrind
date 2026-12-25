function maxGold(mine) {
    const n = mine.length, m = mine[0].length;

    // The most gold on a path from this cell to the last column.
    function go(r, c) {
        const here = mine[r][c];
        if (c === m - 1) return here;
        let ahead = 0;
        for (let nr = r - 1; nr <= r + 1; nr++) {
            if (nr >= 0 && nr < n) ahead = Math.max(ahead, go(nr, c + 1));
        }
        return here + ahead;
    }

    let answer = 0;
    for (let r = 0; r < n; r++) answer = Math.max(answer, go(r, 0));
    return answer;
}
