function maxSizeSlices(slices) {
    const NEG = -1e18;
    const picks = Math.floor(slices.length / 3);
    const bestRow = (values) => {
        const len = values.length;
        const best = [];
        for (let i = 0; i <= len; i++) {
            best.push(new Array(picks + 1).fill(NEG));
            best[i][0] = 0;
        }
        for (let i = 1; i <= len; i++) {
            for (let j = 1; j <= picks; j++) {
                const skip = best[i - 1][j];
                const take = best[Math.max(i - 2, 0)][j - 1] + values[i - 1];
                best[i][j] = Math.max(skip, take);
            }
        }
        return best[len][picks];
    };
    return Math.max(bestRow(slices.slice(0, -1)), bestRow(slices.slice(1)));
}
