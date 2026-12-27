function earliestSlot(intervals, duration) {
    const candidates = [0]; // the earliest fit starts at 0 or where a meeting ends
    for (const [start, end] of intervals) candidates.push(end);
    candidates.sort((a, b) => a - b);
    for (const candidate of candidates) {
        const finish = candidate + duration;
        if (finish > 1440) break; // later starts run past midnight too
        let fits = true;
        for (const [start, end] of intervals) {
            if (start < finish && candidate < end) { // the two share some time
                fits = false;
                break;
            }
        }
        if (fits) return candidate;
    }
    return -1;
}
