function maxTaskAssign(tasks, workers, pills, strength) {
    const sortedTasks = [...tasks].sort((a, b) => a - b);
    const sortedWorkers = [...workers].sort((a, b) => a - b);

    const canFinish = (k) => {
        const window = [];  // tasks reachable with a pill, easiest first; head is the index of the front
        let head = 0, nextTask = 0, left = pills;
        for (let i = sortedWorkers.length - k; i < sortedWorkers.length; i++) {
            const w = sortedWorkers[i];
            while (nextTask < k && sortedTasks[nextTask] <= w + strength) {
                window.push(sortedTasks[nextTask++]);
            }
            if (head < window.length && window[head] <= w) {
                head++;
            } else if (head < window.length && left > 0) {
                window.pop();
                left--;
            } else {
                return false;
            }
        }
        return true;
    };

    let lo = 0, hi = Math.min(sortedTasks.length, sortedWorkers.length);
    while (lo < hi) {
        const mid = Math.floor((lo + hi + 1) / 2);
        if (canFinish(mid)) {
            lo = mid;
        } else {
            hi = mid - 1;
        }
    }
    return lo;
}
