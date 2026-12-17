function canFinish(numCourses, prerequisites) {
    const unlocks = Array.from({ length: numCourses }, () => []);
    for (const [course, needed] of prerequisites) {
        unlocks[needed].push(course);
    }
    for (let start = 0; start < numCourses; start++) {
        const seen = new Set();
        const stack = [...unlocks[start]];
        while (stack.length > 0) {
            const course = stack.pop();
            if (course === start) {
                return false;  // the search came back round to where it began
            }
            if (!seen.has(course)) {
                seen.add(course);
                stack.push(...unlocks[course]);
            }
        }
    }
    return true;
}
