/**
 * @param {string[]} tasks
 * @param {number} n
 * @return {number}
 */
function leastInterval(tasks, n) {
    const jobsLeft = new Array(26).fill(0);
    for (const t of tasks) {
        jobsLeft[t.charCodeAt(0) - 65]++;
    }
    // The first interval at which each letter may run again.
    const freeAt = new Array(26).fill(1);
    let remaining = tasks.length;
    let slot = 0;
    while (remaining > 0) {
        slot++;
        let pick = -1;
        for (let i = 0; i < 26; i++) {
            if (jobsLeft[i] > 0 && freeAt[i] <= slot && (pick < 0 || jobsLeft[i] > jobsLeft[pick])) {
                pick = i;
            }
        }
        if (pick >= 0) {
            jobsLeft[pick]--;
            freeAt[pick] = slot + n + 1;
            remaining--;
        }
    }
    return slot;
}
