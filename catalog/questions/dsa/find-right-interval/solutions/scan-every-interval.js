function findRightInterval(intervals) {
    const n = intervals.length;
    const answer = new Array(n);
    for (let i = 0; i < n; i++) {
        const end = intervals[i][1];
        let best = -1; // the far-enough interval with the smallest start so far
        for (let j = 0; j < n; j++) {
            const start = intervals[j][0];
            if (start >= end && (best === -1 || start < intervals[best][0])) {
                best = j;
            }
        }
        answer[i] = best;
    }
    return answer;
}
