function findOrder(numCourses, prerequisites) {
    const waiting = new Array(numCourses).fill(0); // how many untaken courses each one still needs
    const unlocks = Array.from({ length: numCourses }, () => []);
    for (const [a, b] of prerequisites) {
        waiting[a]++;
        unlocks[b].push(a);
    }
    const ready = [];
    for (let c = 0; c < numCourses; c++) if (waiting[c] === 0) ready.push(c);
    const order = [];
    // `front` moves along the queue, so taking a course never shifts the rest.
    for (let front = 0; front < ready.length; front++) {
        const course = ready[front];
        order.push(course);
        const freed = [];
        for (const later of unlocks[course]) if (--waiting[later] === 0) freed.push(later);
        ready.push(...freed);
    }
    // A course left out waits on another one left out, so there is a loop.
    return order.length === numCourses ? order : [];
}
