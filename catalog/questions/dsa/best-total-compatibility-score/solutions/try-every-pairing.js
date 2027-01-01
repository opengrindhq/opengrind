function maxCompatibilitySum(students, mentors) {
    const m = students.length;
    const score = students.map((s) => mentors.map((t) => s.filter((a, q) => a === t[q]).length));
    const free = new Array(m).fill(true);
    let best = -1;

    function place(k, total) {
        if (k === m) {
            const full = total;
            best = Math.max(best, full);
            return;
        }
        for (let j = 0; j < m; j++) {
            if (free[j]) {
                free[j] = false;
                const gain = score[k][j];
                place(k + 1, total + gain);
                free[j] = true;
            }
        }
    }

    place(0, 0);
    return best;
}
