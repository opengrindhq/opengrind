function findOrder(numCourses, prerequisites) {
    const waiting = new Array(numCourses).fill(0);
    const unlocks = Array.from({ length: numCourses }, () => []);
    for (const [a, b] of prerequisites) {
        waiting[a]++;
        unlocks[b].push(a);
    }
    const ready = [];
    for (let c = 0; c < numCourses; c++) if (waiting[c] === 0) ready.push(c);
    const order = [];
    for (let i = 0; i < ready.length; i++) {
        const c = ready[i];
        order.push(c);
        for (const nxt of unlocks[c]) if (--waiting[nxt] === 0) ready.push(nxt);
    }
    return order.length === numCourses ? order : [];
}
