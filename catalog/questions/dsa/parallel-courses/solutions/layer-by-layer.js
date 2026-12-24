/**
 * @param {number} n
 * @param {number[][]} relations
 * @return {number}
 */
function minimumSemesters(n, relations) {
    const unlocks = Array.from({length: n + 1}, () => []);
    const waiting = new Array(n + 1).fill(0); // how many prerequisites of each course are not taken yet
    for (const [a, b] of relations) {
        unlocks[a].push(b);
        waiting[b]++;
    }
    let ready = [];
    for (let c = 1; c <= n; c++) {
        if (waiting[c] === 0) ready.push(c);
    }
    let semesters = 0, taken = 0;
    while (ready.length > 0) {
        semesters++;
        const took = ready; // this semester takes everything that was ready when it began
        ready = []; // what opens now has to wait for the next semester
        for (const c of took) {
            taken++;
            for (const later of unlocks[c]) {
                waiting[later]--;
                if (waiting[later] === 0) ready.push(later);
            }
        }
    }
    // A course never taken waits on another one never taken, so there is a loop.
    return taken === n ? semesters : -1;
}
