function minMaxGap(values, k) {
    const n = values.length;
    const width = n - k - 1;
    const gaps = [];
    for (let i = 0; i + 1 < n; i++) gaps.push(values[i + 1] - values[i]);
    const dq = [];
    let head = 0;
    let best = Infinity;
    for (let i = 0; i < gaps.length; i++) {
        while (dq.length > head && gaps[dq[dq.length - 1]] <= gaps[i]) dq.pop();
        dq.push(i);
        if (dq[head] <= i - width) head++;
        if (i >= width - 1) best = Math.min(best, gaps[dq[head]]);
    }
    return best;
}
