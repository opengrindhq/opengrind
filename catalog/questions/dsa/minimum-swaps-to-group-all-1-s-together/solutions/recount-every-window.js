function minSwapsToGroup(data) {
    // Count the 1s inside every placement of the block from scratch.
    let t = 0;
    for (const x of data) t += x;
    let best = t;
    for (let start = 0; start <= data.length - t; start++) {
        const end = start + t - 1;
        let ones = 0;
        for (let i = start; i <= end; i++) ones += data[i];
        const swaps = t - ones;
        best = Math.min(best, swaps);
    }
    return best;
}
