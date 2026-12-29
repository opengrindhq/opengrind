function finishTimes(order, cpus, duration) {
    const finish = [];
    for (let i = 0; i < order.length; i++) {
        const ready = order[i];
        const before = i - cpus; // the process whose CPU frees up first
        const free = before >= 0 ? finish[before] : 0;
        const begin = Math.max(ready, free);
        finish.push(begin + duration);
    }
    return finish;
}

function minCpus(starts, duration) {
    const order = [...starts].sort((a, b) => a - b);
    const n = order.length;
    const target = order[n - 1] + duration;

    let lo = 1, hi = n; // with n CPUs nobody waits
    while (lo < hi) {
        const mid = Math.floor((lo + hi) / 2);
        const finish = finishTimes(order, mid, duration);
        const last = finish[n - 1]; // the last in line is the last to finish
        if (last <= target) hi = mid; // more CPUs work too; mid may still be the fewest
        else lo = mid + 1; // fewer CPUs fail too
    }
    return lo;
}
