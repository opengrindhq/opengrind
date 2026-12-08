/**
 * @param {number[]} skills
 * @param {number} k
 * @return {number}
 */
function findWinningPlayer(skills, k) {
    const n = skills.length;
    let strongest = 0;
    for (let i = 1; i < n; i++) {
        if (skills[i] > skills[strongest]) strongest = i;
    }
    // A plain array with a moving head stands in for the queue.
    const waiting = [];
    for (let i = 1; i < n; i++) waiting.push(i);
    let head = 0;
    let champion = 0;
    let streak = 0;
    while (true) {
        if (champion === strongest) return champion;
        const challenger = waiting[head++];
        if (skills[champion] > skills[challenger]) {
            streak++;
            waiting.push(challenger);
        } else {
            waiting.push(champion);
            champion = challenger;
            streak = 1;
        }
        if (streak === k) return champion;
    }
}
