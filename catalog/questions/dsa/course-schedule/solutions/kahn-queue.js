function canFinish(numCourses, prerequisites) {
    const waiting = new Array(numCourses).fill(0);
    const unlocks = Array.from({ length: numCourses }, () => []);
    for (const [course, needed] of prerequisites) {
        waiting[course]++;
        unlocks[needed].push(course);
    }
    const ready = [];
    for (let c = 0; c < numCourses; c++) {
        if (waiting[c] === 0) {
            ready.push(c);
        }
    }
    let done = 0;
    while (ready.length > 0) {
        const c = ready.pop();
        done++;
        for (const next of unlocks[c]) {
            waiting[next]--;
            if (waiting[next] === 0) {
                ready.push(next);
            }
        }
    }
    return done === numCourses;
}
