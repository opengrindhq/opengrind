function minInterval(intervals, queries) {
    const answers = [];
    for (const q of queries) {
        let best = -1;
        for (const [left, right] of intervals) {
            if (left <= q && q <= right) {
                const size = right - left + 1;
                if (best === -1 || size < best) best = size;
            }
        }
        answers.push(best);
    }
    return answers;
}
