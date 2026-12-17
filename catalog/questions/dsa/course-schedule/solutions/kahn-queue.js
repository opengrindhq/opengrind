function canFinish(numCourses, prerequisites) {
    const waiting = new Array(numCourses).fill(0);  // how many unfinished courses each one still needs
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
        const taken = ready.pop();
        done++;
        const freed = [];
        for (const later of unlocks[taken]) {
            waiting[later]--;
            if (waiting[later] === 0) {
                freed.push(later);
            }
        }
        ready.push(...freed);
    }
    return done === numCourses;
}
