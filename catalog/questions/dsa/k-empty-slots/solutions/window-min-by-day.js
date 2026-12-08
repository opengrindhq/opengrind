function kEmptySlots(bulbs, k) {
    const n = bulbs.length;
    const day = new Array(n);
    for (let d = 1; d <= n; d++) day[bulbs[d - 1] - 1] = d;
    let best = -1;
    const dq = [];
    let head = 0;
    for (let j = 0; j < n; j++) {
        while (dq.length > head && day[dq[dq.length - 1]] >= day[j]) dq.pop();
        dq.push(j);
        while (head < dq.length && dq[head] < j - k + 1) head++;
        const a = j - k, b = j + 1;
        if (a >= 0 && b < n) {
            const lo = Math.max(day[a], day[b]);
            const inner = k > 0 ? day[dq[head]] : n + 1;
            if (inner > lo && (best === -1 || lo < best)) best = lo;
        }
    }
    return best;
}
