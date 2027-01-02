/**
 * @param {number[]} skills
 * @param {number} k
 * @return {number}
 */
function findWinningPlayer(skills, k) {
    const n = skills.length;
    const queue = [];
    for (let i = 1; i < n; i++) queue.push(i);
    // The line always holds n - 1 players, so the loser takes the place just left empty.
    // `front` then moves on one, going round the array, and that place becomes the rear.
    let front = 0;
    let champion = 0;
    let streak = 0;
    while (streak < k) {
        const challenger = queue[front];
        let loser;
        if (skills[champion] > skills[challenger]) {
            loser = challenger;
            streak++;
        } else {
            loser = champion;
            champion = challenger;
            streak = 1;
        }
        queue[front] = loser;
        front = front + 1 === queue.length ? 0 : front + 1;
    }
    return champion;
}
