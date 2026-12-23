function minSwapsToGroup(data) {
    // The block is as long as the number of 1s. Each swap brings one 1 into it and sends one 0 out,
    // so a placement costs its count of 0s.
    let t = 0;
    for (const x of data) t += x;
    let ones = 0;
    for (let i = 0; i < t; i++) ones += data[i];
    let best = t - ones;
    for (let end = t; end < data.length; end++) {
        const start = end - t + 1;
        const entering = data[end];
        const leaving = data[start - 1];
        ones += entering - leaving;
        const swaps = t - ones;
        best = Math.min(best, swaps);
    }
    return best;
}
