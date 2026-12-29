function minMoves(arr) {
    const n = arr.length;
    const INF = 1000000000;
    // fewest[i][j]: the fewest moves that clear places i to j. An empty stretch has i = j + 1, and stays 0.
    // inside[i][j]: moves made between i and j, so that what stays there is a palindrome or nothing.
    // kept[i][j]: place i stays, alone or with a mate. Moves that take out the others before j.
    // together[i][j]: moves that clear i to j when i and j leave in the same move.
    const fewest = [], inside = [], kept = [], together = [];
    for (let i = 0; i < n; i++) {
        fewest.push(new Array(n).fill(0));
        inside.push(new Array(n).fill(0));
        kept.push(new Array(n).fill(INF));
        together.push(new Array(n).fill(INF));
    }
    fewest.push(new Array(n).fill(0));
    for (let length = 1; length <= n; length++) {
        for (let i = 0; i + length - 1 < n; i++) {
            const j = i + length - 1;
            if (i < j) {
                let best = fewest[i + 1][j - 1]; // nothing stays between them
                for (let stay = i + 1; stay < j; stay++) { // the first value that stays
                    best = Math.min(best, fewest[i + 1][stay - 1] + kept[stay][j]);
                }
                inside[i][j] = best;
            }
            let best = INF;
            for (let mate = i; mate < j; mate++) { // mate === i: it stays alone, in the centre
                if (arr[mate] === arr[i]) best = Math.min(best, inside[i][mate] + fewest[mate + 1][j - 1]);
            }
            kept[i][j] = best;
            if (i === j) together[i][j] = 1;
            else if (arr[i] === arr[j]) together[i][j] = 1 + inside[i][j];
            best = INF;
            for (let last = i; last <= j; last++) { // the last value in the first value's move
                best = Math.min(best, together[i][last] + fewest[last + 1][j]);
            }
            fewest[i][j] = best;
        }
    }
    return fewest[0][n - 1];
}
