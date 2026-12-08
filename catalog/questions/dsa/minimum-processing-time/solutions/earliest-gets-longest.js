/**
 * @param {number[]} processorTime
 * @param {number[]} tasks
 * @return {number}
 */
function minProcessingTime(processorTime, tasks) {
    const starts = [...processorTime].sort((a, b) => a - b);
    const longestFirst = [...tasks].sort((a, b) => b - a);
    let best = 0;
    for (let i = 0; i < starts.length; i++) {
        best = Math.max(best, starts[i] + longestFirst[4 * i]);
    }
    return best;
}
