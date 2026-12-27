function findMinStep(board, hand) {
    const IMPOSSIBLE = 1000000;
    const memo = new Map();

    const collapse = (row) => {
        let removed = true;
        while (removed) {
            removed = false;
            let i = 0;
            while (i < row.length) {
                let j = i;
                while (j < row.length && row[j] === row[i]) j++;
                if (j - i >= 3) {
                    row = row.slice(0, i) + row.slice(j);
                    removed = true;
                    break;
                }
                i = j;
            }
        }
        return row;
    };

    const solve = (row, rest) => {
        if (row.length === 0) return 0;
        if (rest.length === 0) return IMPOSSIBLE;
        const key = row + "|" + rest;
        if (memo.has(key)) return memo.get(key);
        let best = IMPOSSIBLE;
        for (let k = 0; k < rest.length; k++) {
            if (k > 0 && rest[k] === rest[k - 1]) continue;
            const ball = rest[k];
            const left = rest.slice(0, k) + rest.slice(k + 1);
            for (let pos = 0; pos <= row.length; pos++) {
                const placed = row.slice(0, pos) + ball + row.slice(pos);
                const onLeft = pos > 0 && row[pos - 1] === ball;
                const onRight = pos < row.length && row[pos] === ball;
                const touches = onLeft || onRight;
                const splitsPair = pos > 0 && pos < row.length && row[pos - 1] === row[pos];
                if (!touches && !splitsPair) continue;  // the ball would join nothing and hold nothing apart
                const after = collapse(placed);
                const below = solve(after, left);
                const turns = 1 + below;
                best = Math.min(best, turns);
            }
        }
        memo.set(key, best);
        return best;
    };

    const result = solve(collapse(board), [...hand].sort().join(""));
    return result >= IMPOSSIBLE ? -1 : result;
}
