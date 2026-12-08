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
    for (let a = 0; a <= w1; a++) {
        for (let b = 0; b <= w2; b++) {
            if (reach[a][b]) best = Math.max(best, a + b);
        }
    }
    return best;
}
