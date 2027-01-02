function minimumOperations(nums, start, goal) {
    let values = [start];
    // A shortest route starts a step from each value at most once, so 1001 rounds are enough.
    for (let count = 1; count <= 1001; count++) {
        const landed = [];
        const seenThisRound = new Set();
        for (const x of values) {
            for (const num of nums) {
                const moves = [x + num, x - num, x ^ num];
                for (const y of moves) {
                    if (y === goal) return count;
                    if (y >= 0 && y <= 1000 && !seenThisRound.has(y)) {
                        seenThisRound.add(y);
                        landed.push(y);
                    }
                }
            }
        }
        values = landed;
    }
    return -1;
}
