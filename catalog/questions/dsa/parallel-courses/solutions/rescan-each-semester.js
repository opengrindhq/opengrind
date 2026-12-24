/**
 * @param {number} n
 * @param {number[][]} relations
 * @return {number}
 */
function minimumSemesters(n, relations) {
    const done = new Set();
    let semesters = 0;
    while (done.size < n) {
        const took = []; // what this semester takes
        const skipped = []; // what it checks and has to leave for a later semester
        for (let c = 1; c <= n; c++) {
            if (done.has(c)) continue;
            let blocked = false;
            for (const [a, b] of relations) {
                if (b === c && !done.has(a)) {
                    blocked = true;
                    break;
                }
            }
            if (blocked) skipped.push(c);
            else took.push(c);
        }
        if (took.length === 0) return -1; // nothing changed, so no later semester can take anything either
        for (const c of took) done.add(c); // only now, so no course follows a prerequisite within one semester
        semesters++;
    }
    return semesters;
}
