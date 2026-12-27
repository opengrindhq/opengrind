function maxSizeSlices(slices) {
    const NEG = -1e18;
    const picks = Math.floor(slices.length / 3);
    const length = slices.length - 1; // each row leaves one slice out
    let answer = 0;
    // The first and last slices touch, so you never get both. Solve the row that starts at slice 0
    // and leaves out the last slice, then the row that starts at slice 1 and leaves out the first.
    for (let first = 0; first <= 1; first++) {
        // best[i][j]: the most from the row's first i slices with j of them taken, no two of them touching.
        const best = [];
        for (let i = 0; i <= length; i++) {
            best.push(new Array(picks + 1).fill(NEG));
            best[i][0] = 0;
        }
        for (let i = 1; i <= length; i++) {
            const at = first + i - 1;
            const size = slices[at];
            for (let j = 1; j <= picks; j++) {
                const skip = best[i - 1][j];
                const before = best[Math.max(i - 2, 0)][j - 1];
                const take = before + size;
                best[i][j] = Math.max(skip, take);
            }
        }
        answer = Math.max(answer, best[length][picks]);
    }
    return answer;
}
