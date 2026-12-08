function minRooms(intervals) {
    const n = intervals.length;
    const starts = intervals.map(iv => iv[0]).sort((a, b) => a - b);
    const ends = intervals.map(iv => iv[1]).sort((a, b) => a - b);
    let busy = 0, best = 0, i = 0, j = 0;
    while (i < n) {
        if (starts[i] < ends[j]) {
            busy++;
            best = Math.max(best, busy);
            i++;
        } else {
            busy--;
            j++;
        }
    }
    return best;
}
