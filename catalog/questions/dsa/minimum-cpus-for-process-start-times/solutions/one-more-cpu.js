function minCpus(starts, duration) {
    const order = [...starts].sort((a, b) => a - b);
    const n = order.length;
    const target = order[n - 1] + duration;

    for (let cpus = 1; cpus <= n; cpus++) {
        const finish = [];
        for (let i = 0; i < n; i++) {
            const ready = order[i];
            const before = i - cpus; // the process whose CPU frees up first
            const free = before >= 0 ? finish[before] : 0;
            const begin = Math.max(ready, free);
            const end = begin + duration;
            finish.push(end);
            if (end > target) break; // nobody after this one ends any earlier
        }
        if (finish[finish.length - 1] <= target) return cpus;
    }
    return n;
}
