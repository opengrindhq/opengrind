function minSwapsToGroup(data) {
    let t = 0;
    for (const x of data) t += x;
    let ones = 0;
    for (let i = 0; i < t; i++) ones += data[i];
    let best = t - ones;
    for (let i = t; i < data.length; i++) {
        ones += data[i] - data[i - t];
        best = Math.min(best, t - ones);
    }
    return best;
}
