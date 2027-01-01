/**
 * @param {number} n
 * @param {number[][]} logs
 * @param {number} x
 * @param {number[]} queries
 * @return {number[]}
 */
function countServers(n, logs, x, queries) {
    const byTime = logs.slice().sort((a, b) => a[1] - b[1]);
    const order = queries.map((_, i) => i).sort((a, b) => queries[a] - queries[b]);
    const hits = new Array(n + 1).fill(0);  // requests from each server inside the current window
    let active = 0;                         // servers with at least one request inside the window
    let added = 0, removed = 0;
    const answer = new Array(queries.length).fill(0);
    for (const i of order) {
        const q = queries[i];
        const start = q - x;
        while (added < byTime.length && byTime[added][1] <= q) {
            const server = byTime[added][0];
            if (hits[server] === 0) active++;
            hits[server]++;
            added++;
        }
        while (removed < added && byTime[removed][1] < start) {
            const server = byTime[removed][0];
            hits[server]--;
            if (hits[server] === 0) active--;
            removed++;
        }
        answer[i] = n - active;
    }
    return answer;
}
