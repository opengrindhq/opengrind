function maxPriorityQueuePops(kinds, values) {
    const pool = [];
    const out = [];
    for (let op = 0; op < kinds.length; op++) {
        if (kinds[op] === 1) {
            pool.push(values[op]);
        } else if (pool.length === 0) {
            out.push(-1);
        } else {
            let best = 0;
            for (let i = 1; i < pool.length; i++) {
                if (pool[i] > pool[best]) best = i;
            }
            out.push(pool[best]);
            pool[best] = pool[pool.length - 1];
            pool.pop();
        }
    }
    return out;
}
