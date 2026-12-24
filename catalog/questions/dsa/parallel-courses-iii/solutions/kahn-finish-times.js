/**
 * @param {number} n
 * @param {number[][]} relations
 * @param {number[]} time
 * @return {number}
 */
function minimumTime(n, relations, time) {
    const after = Array.from({ length: n + 1 }, () => []);
    const waiting = new Array(n + 1).fill(0);
    const readyAt = new Array(n + 1).fill(0);
    for (const [before, course] of relations) {
        after[before].push(course);
        waiting[course]++;
    }
    const ready = [];
    for (let c = 1; c <= n; c++) {
        if (waiting[c] === 0) ready.push(c);
    }
    let latest = 0;
    for (let head = 0; head < ready.length; head++) {
        const course = ready[head];
        const start = readyAt[course];
        const finish = start + time[course - 1];
        latest = Math.max(latest, finish);
        for (const later of after[course]) {
            readyAt[later] = Math.max(readyAt[later], finish);
            if (--waiting[later] === 0) ready.push(later);
        }
    }
    return latest;
}
