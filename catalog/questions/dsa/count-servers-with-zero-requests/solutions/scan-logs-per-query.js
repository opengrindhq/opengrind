/**
 * @param {number} n
 * @param {number[][]} logs
 * @param {number} x
 * @param {number[]} queries
 * @return {number[]}
 */
function countServers(n, logs, x, queries) {
    const answer = [];
    for (const q of queries) {
        const start = q - x;
        const busy = new Set();  // servers with at least one request inside the window
        for (const [server, time] of logs) {
            if (start <= time && time <= q) busy.add(server);
        }
        answer.push(n - busy.size);
    }
    return answer;
}
