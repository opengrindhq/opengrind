function minimumOneBitOperations(n) {
    const steps = new Map([[n, 0]]);
    const queue = [n];
    for (let front = 0; front < queue.length; front++) {
        const value = queue[front];
        const moves = steps.get(value);
        if (value === 0) return moves;
        const lowest = value & -value;
        const first = value ^ 1;              // flip bit 0
        const second = value ^ (lowest << 1); // flip the bit just above the lowest 1
        for (const nxt of [first, second]) {
            if (!steps.has(nxt)) {
                steps.set(nxt, moves + 1);
                queue.push(nxt);
            }
        }
    }
    return -1;
}
