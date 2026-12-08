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
    const queue = [];
    for (let c = 1; c <= n; c++) {
        if (waiting[c] === 0) queue.push(c);
    }
    let latest = 0;
    for (let head = 0; head < queue.length; head++) {
        const course = queue[head];
        const finish = readyAt[course] + time[course - 1];
        latest = Math.max(latest, finish);
        for (const next of after[course]) {
            readyAt[next] = Math.max(readyAt[next], finish);
            if (--waiting[next] === 0) queue.push(next);
        }
    }
    return latest;
}
