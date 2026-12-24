function checkIfPrerequisite(numCourses, prerequisites, queries) {
    const after = Array.from({ length: numCourses }, () => []);
    for (const [a, b] of prerequisites) {
        after[a].push(b);
    }
    const answers = [];
    for (const [u, v] of queries) {
        const seen = new Set([u]);
        const stack = [u];
        let found = false;
        while (stack.length > 0 && !found) {
            const course = stack.pop();
            for (const nxt of after[course]) {
                if (nxt === v) {
                    found = true;
                    break;
                }
                if (!seen.has(nxt)) {
                    seen.add(nxt);
                    stack.push(nxt);
                }
            }
        }
        answers.push(found);
    }
    return answers;
}
