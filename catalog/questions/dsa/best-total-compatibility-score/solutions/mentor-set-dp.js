function maxCompatibilitySum(students, mentors) {
    const m = students.length;
    const score = [];
    for (let i = 0; i < m; i++) {
        score.push([]);
        for (let j = 0; j < m; j++) {
            let same = 0;
            for (let k = 0; k < students[i].length; k++) {
                if (students[i][k] === mentors[j][k]) {
                    same++;
                }
            }
            score[i].push(same);
        }
    }
    const best = new Array(1 << m).fill(-1);
    best[0] = 0;
    for (let taken = 0; taken < (1 << m); taken++) {
        if (best[taken] < 0) {
            continue;
        }
        let k = 0;
        for (let bits = taken; bits; bits >>= 1) {
            k += bits & 1;
        }
        if (k === m) {
            continue;
        }
        for (let j = 0; j < m; j++) {
            if (taken & (1 << j)) {
                continue;
            }
            const nxt = taken | (1 << j);
            const gain = score[k][j];
            const total = best[taken] + gain;
            const kept = Math.max(best[nxt], total);
            best[nxt] = kept;
        }
    }
    return best[(1 << m) - 1];
}
