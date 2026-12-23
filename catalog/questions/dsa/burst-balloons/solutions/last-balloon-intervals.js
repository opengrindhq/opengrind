function maxCoins(nums) {
    // Pad both ends with a 1. Those two balloons never burst.
    const values = [1, ...nums, 1];
    const size = values.length;
    // best[l][r]: the most coins from every balloon strictly between l and r, with l and r kept.
    const best = Array.from({ length: size }, () => new Array(size).fill(0));
    // byRight[r][l] is best[l][r], so the column for r can be read like a row.
    const byRight = Array.from({ length: size }, () => new Array(size).fill(0));
    for (let length = 2; length < size; length++) {
        for (let left = 0; left + length < size; left++) {
            const right = left + length;
            const outer = values[left] * values[right];
            let top = 0;
            for (let mid = left + 1; mid < right; mid++) {
                const before = best[left][mid];
                const after = byRight[right][mid];
                const burst = outer * values[mid];
                const coins = before + burst + after;
                if (coins > top) top = coins;
            }
            best[left][right] = top;
            byRight[right][left] = top;
        }
    }
    return best[0][size - 1];
}
