/**
 * @param {number[][]} tasks
 * @param {number} totalTime
 * @return {number}
 */
function maxTasks(tasks, totalTime) {
    const n = tasks.length;
    const byTime = Array.from({length: n}, (_, i) => i);
    byTime.sort((a, b) => tasks[a][1] - tasks[b][1]);
    const byPos = Array.from({length: n}, (_, i) => i);
    byPos.sort((a, b) => tasks[a][0] - tasks[b][0]);
    const rank = new Array(n);
    for (let r = 0; r < n; r++) rank[byTime[r]] = r + 1;
    const countTree = new Array(n + 1).fill(0);
    const timeTree = new Array(n + 1).fill(0);
    let top = 1;
    while (top * 2 <= n) top *= 2;
    let best = 0;
    for (const i of byPos) {
        const duration = tasks[i][1];
        for (let j = rank[i]; j <= n; j += j & -j) {
            countTree[j]++;
            timeTree[j] += duration;
        }
        const budget = totalTime - 2 * tasks[i][0];
        let idx = 0, got = 0, used = 0;
        for (let step = top; step > 0; step >>= 1) {
            const nxt = idx + step;
            if (nxt <= n && used + timeTree[nxt] <= budget) {
                idx = nxt;
                used += timeTree[nxt];
                got += countTree[nxt];
            }
        }
        best = Math.max(best, got);
    }
    return best;
}
