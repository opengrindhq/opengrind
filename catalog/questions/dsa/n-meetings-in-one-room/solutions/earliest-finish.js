function maxMeetings(starts, ends) {
    const order = starts.map((_, i) => i).sort((a, b) => ends[a] - ends[b]);
    let count = 0, lastEnd = -1;
    for (const i of order) {
        if (starts[i] > lastEnd) {
            count++;
            lastEnd = ends[i];
        }
    }
    return count;
}
