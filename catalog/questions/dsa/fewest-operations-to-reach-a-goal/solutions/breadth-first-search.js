function minimumOperations(nums, start, goal) {
    const steps = new Array(1001).fill(-1);
    steps[start] = 0;
    const queue = [start];
    for (let head = 0; head < queue.length; head++) {
        const x = queue[head];
        for (const num of nums) {
            for (const y of [x + num, x - num, x ^ num]) {
                if (y === goal) return steps[x] + 1;
                if (y >= 0 && y <= 1000 && steps[y] === -1) {
                    steps[y] = steps[x] + 1;
                    queue.push(y);
                }
            }
        }
    }
    return -1;
}
