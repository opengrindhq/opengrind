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
    // A plain array with a moving front stands in for the queue. At most n - 1 games are played.
    const queue = [];
    for (let i = 1; i < n; i++) queue.push(i);
    let front = 0;
    let champion = 0;
    let streak = 0;
    while (true) {
        if (champion === strongest) return champion;
        const challenger = queue[front++];
        let loser;
        if (skills[champion] > skills[challenger]) {
            loser = challenger;
            streak++;
        } else {
            loser = champion;
            champion = challenger;
            streak = 1;
        }
        queue.push(loser);
        if (streak === k) return champion;
    }
}
