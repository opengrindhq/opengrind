function earliestSlot(intervals, duration) {
    const meetings = [...intervals].sort((a, b) => a[0] - b[0]);
    let cursor = 0;
    for (const [start, end] of meetings) {
        if (start - cursor >= duration) return cursor;
        cursor = Math.max(cursor, end);
    }
    return 1440 - cursor >= duration ? cursor : -1;
}
