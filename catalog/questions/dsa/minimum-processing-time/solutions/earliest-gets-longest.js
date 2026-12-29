/**
 * @param {number[]} processorTime
 * @param {number[]} tasks
 * @return {number}
 */
function minProcessingTime(processorTime, tasks) {
    const starts = [...processorTime].sort((a, b) => a - b);
    const longestFirst = [...tasks].sort((a, b) => b - a);
    let latest = 0;
    for (let i = 0; i < starts.length; i++) {
        const freeAt = starts[i];
        // Each processor's group is the next four tasks, and the first of them is its longest.
        const first = 4 * i;
        const longest = longestFirst[first];
        const finish = freeAt + longest;
        latest = Math.max(latest, finish);
    }
    return latest;
}
