function scheduleCourse(courses) {
    courses.sort((a, b) => a[1] - b[1]);
    const limit = courses[courses.length - 1][1]; // the latest last day
    // best[t]: the most courses that take exactly t days in total with every last day met, or -1 if none.
    const best = new Array(limit + 1).fill(-1);
    best[0] = 0;
    for (const [duration, lastDay] of courses) {
        for (let t = lastDay; t >= duration; t--) { // downward, so a course is never counted twice
            const before = t - duration;
            if (best[before] >= 0) best[t] = Math.max(best[t], best[before] + 1);
        }
    }
    return Math.max(...best);
}
