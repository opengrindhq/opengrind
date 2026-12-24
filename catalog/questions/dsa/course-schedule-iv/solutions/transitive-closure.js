function checkIfPrerequisite(numCourses, prerequisites, queries) {
    const reach = Array.from({ length: numCourses }, () => new Array(numCourses).fill(false));
    for (const [a, b] of prerequisites) {
        reach[a][b] = true;
    }
    // Let each course take a turn as the middle stop: every course before it now reaches every course after it.
    for (let mid = 0; mid < numCourses; mid++) {
        const before = [];
        const after = [];
        for (let course = 0; course < numCourses; course++) {
            if (reach[course][mid]) before.push(course);
            if (reach[mid][course]) after.push(course);
        }
        for (const start of before) {
            for (const end of after) {
                reach[start][end] = true;
            }
        }
    }
    return queries.map(([u, v]) => reach[u][v]);
}
