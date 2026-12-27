function popcount(x) {
    let count = 0;
    while (x) {
        x &= x - 1;
        count++;
    }
    return count;
}

function minNumberOfSemesters(n, relations, k) {
    // A set of courses is one number: course c + 1 is the bit 1 << c.
    const need = new Array(n).fill(0);
    for (const [before, after] of relations) need[after - 1] |= 1 << (before - 1);
    const full = (1 << n) - 1;
    const unreached = n + 1;
    const best = new Array(1 << n).fill(unreached); // fewest semesters that finish exactly this set
    best[0] = 0;
    for (let done = 0; done < full; done++) {
        if (best[done] === unreached) continue;
        let openCourses = 0;
        for (let c = 0; c < n; c++) {
            if (!((done >> c) & 1) && (need[c] & done) === need[c]) openCourses |= 1 << c;
        }
        const take = Math.min(k, popcount(openCourses)); // finishing more courses never hurts, so fill the semester
        const semesters = best[done] + 1;
        for (let pick = openCourses; pick > 0; pick = (pick - 1) & openCourses) {
            if (popcount(pick) !== take) continue;
            const after = done | pick;
            best[after] = Math.min(best[after], semesters);
        }
    }
    return best[full];
}
