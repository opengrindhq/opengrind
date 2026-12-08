function countPaths(w, h, a, b) {
    const mod = 1000000007;
    const ways = Array.from({length: w}, () => new Array(h).fill(0));
    const back = Array.from({length: w}, () => new Array(h).fill(0));
    ways[0][0] = 1;
    for (let x = 1; x < w; x++) {
        for (let y = 0; y < h; y++) {
            let total = 0;
            for (let py = y - 1; py <= y + 1; py++) {
                if (py >= 0 && py < h) total += ways[x - 1][py];
            }
            ways[x][y] = total % mod;
        }
    }
    back[w - 1][0] = 1;
    for (let x = w - 2; x >= 0; x--) {
        for (let y = 0; y < h; y++) {
            let total = 0;
            for (let ny = y - 1; ny <= y + 1; ny++) {
                if (ny >= 0 && ny < h) total += back[x + 1][ny];
            }
            back[x][y] = total % mod;
        }
    }
    const through = Number(BigInt(ways[a][b]) * BigInt(back[a][b]) % BigInt(mod));
    return [ways[w - 1][0], through];
}
