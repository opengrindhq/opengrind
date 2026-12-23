function findOrder(numCourses, prerequisites) {
    const taken = new Set();
    const order = [];
    while (order.length < numCourses) {
        const took = []; // what this pass takes
        const skipped = []; // what this pass tries and has to leave for the next one
        for (let c = 0; c < numCourses; c++) {
            if (taken.has(c)) continue;
            if (prerequisites.every(([a, b]) => a !== c || taken.has(b))) {
                taken.add(c);
                order.push(c);
                took.push(c);
            } else {
                skipped.push(c);
            }
        }
        if (took.length === 0) return []; // a whole pass took nothing, so no later pass can either
    }
    return order;
}
