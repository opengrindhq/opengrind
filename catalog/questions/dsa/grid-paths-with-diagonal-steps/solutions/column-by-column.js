function countPaths(w, h, a, b) {
    const mod = 1000000007;
    // ways[x][y]: paths from (0, 0) to (x, y)
    const ways = Array.from({length: w}, () => new Array(h).fill(0));
    ways[0][0] = 1;
    for (let x = 1; x < w; x++) {
        for (let y = 0; y < h; y++) {
            const fromBelow = y > 0 ? ways[x - 1][y - 1] : 0;
            const fromSame = ways[x - 1][y];
            const fromAbove = y + 1 < h ? ways[x - 1][y + 1] : 0;
            ways[x][y] = (fromBelow + fromSame + fromAbove) % mod;
        }
    }
    // back[col][row]: paths from (col, row) to (w - 1, 0)
    const back = Array.from({length: w}, () => new Array(h).fill(0));
    back[w - 1][0] = 1;
    for (let col = w - 2; col >= 0; col--) {
        for (let row = 0; row < h; row++) {
            const toBelow = row > 0 ? back[col + 1][row - 1] : 0;
            const toSame = back[col + 1][row];
            const toAbove = row + 1 < h ? back[col + 1][row + 1] : 0;
            back[col][row] = (toBelow + toSame + toAbove) % mod;
        }
    }
    const arriving = ways[a][b];
    const leaving = back[a][b];
    // Any way in joins any way out. The product can pass 2^53, so multiply as BigInt.
    const through = Number(BigInt(arriving) * BigInt(leaving) % BigInt(mod));
    return [ways[w - 1][0], through];
}
