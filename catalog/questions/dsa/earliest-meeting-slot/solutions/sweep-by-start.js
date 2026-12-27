function earliestSlot(intervals, duration) {
    const meetings = [...intervals].sort((a, b) => a[0] - b[0]);
    let cursor = 0; // every start before this one has been ruled out
    for (const [start, end] of meetings) {
        const gap = start - cursor; // the free time before this meeting, below 0 when they overlap
        if (gap >= duration) return cursor;
        cursor = Math.max(cursor, end);
    }
    const rest = 1440 - cursor; // the free time after the last meeting
    return rest >= duration ? cursor : -1;
}
