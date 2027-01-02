function minimumOperations(nums, start, goal) {
    const steps = new Map([[start, 0]]);
    const queue = [start];
    for (let head = 0; head < queue.length; head++) {
        const x = queue[head];
        const stepsHere = steps.get(x);
        const nextSteps = stepsHere + 1;
        for (const num of nums) {
            const moves = [x + num, x - num, x ^ num];
            for (const y of moves) {
                // The goal is checked before the range: the last step may land outside 0 to 1000.
                if (y === goal) return nextSteps;
                if (y >= 0 && y <= 1000 && !steps.has(y)) {
                    steps.set(y, nextSteps);
                    queue.push(y);
                }
            }
        }
    }
    return -1;
}
