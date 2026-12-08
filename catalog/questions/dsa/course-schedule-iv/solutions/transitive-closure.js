function checkIfPrerequisite(numCourses, prerequisites, queries) {
    const reach = Array.from({ length: numCourses }, () => new Array(numCourses).fill(false));
    for (const [a, b] of prerequisites) {
        reach[a][b] = true;
    }
    for (let mid = 0; mid < numCourses; mid++) {
        for (let start = 0; start < numCourses; start++) {
            if (!reach[start][mid]) continue;
            for (let end = 0; end < numCourses; end++) {
                if (reach[mid][end]) reach[start][end] = true;
            }
        }
    }
    return queries.map(([u, v]) => reach[u][v]);
}
