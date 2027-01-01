function maxTaskAssign(tasks, workers, pills, strength) {
    const sortedTasks = [...tasks].sort((a, b) => a - b);
    const sortedWorkers = [...workers].sort((a, b) => a - b);
    const m = sortedWorkers.length;

    // The k easiest tasks against the k strongest workers, walked from the weakest of them up.
    const canFinish = (k) => {
        const window = [];  // positions of untaken tasks within reach of a pill, easiest first; head is the front
        let head = 0, nextTask = 0, left = pills;
        for (let i = m - k; i < m; i++) {
            const w = sortedWorkers[i];
            const reach = w + strength;
            while (nextTask < k && sortedTasks[nextTask] <= reach) {
                window.push(nextTask);
                nextTask++;
            }
            const alone = head < window.length && sortedTasks[window[head]] <= w;
            let task;
            if (alone) {
                task = window[head++];  // the easiest task, with no pill
            } else if (head < window.length && left > 0) {
                left--;
                task = window.pop();  // the hardest task a pill can reach
            } else {
                task = -1;
            }
            if (task < 0) return false;  // this worker has nothing to do, so k is too many
        }
        return true;
    };

    let lo = 0, hi = Math.min(sortedTasks.length, m);
    while (lo < hi) {
        const mid = Math.floor((lo + hi + 1) / 2);
        if (canFinish(mid)) {
            lo = mid;  // mid works, so every smaller count does too
        } else {
            hi = mid - 1;  // mid is too many, so every bigger count is too
        }
    }
    return lo;
}
