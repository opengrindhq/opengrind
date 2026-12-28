function maxPackedWeight(arr, w1, w2) {
    const reach = Array.from({length: w1 + 1}, () => new Array(w2 + 1).fill(false));
    reach[0][0] = true;
    for (const x of arr) {
        for (let a = w1; a >= 0; a--) {
            for (let b = w2; b >= 0; b--) {
                if ((a >= x && reach[a - x][b]) || (b >= x && reach[a][b - x])) {
                    reach[a][b] = true;
                }
            }
        }
    }
    let best = 0;
    for (let first = 0; first <= w1; first++) {
        for (let second = 0; second <= w2; second++) {
            if (reach[first][second]) best = Math.max(best, first + second);
        }
    }
    return best;
}
