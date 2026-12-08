function meetingScheduler(slots1, slots2, duration) {
    const a = [...slots1].sort((x, y) => x[0] - y[0]);
    const b = [...slots2].sort((x, y) => x[0] - y[0]);
    let i = 0, j = 0;
    while (i < a.length && j < b.length) {
        const lo = Math.max(a[i][0], b[j][0]);
        const hi = Math.min(a[i][1], b[j][1]);
        if (hi - lo >= duration) {
            return [lo, lo + duration];
        }
        if (a[i][1] < b[j][1]) {
            i++;
        } else {
            j++;
        }
    }
    return [];
}
