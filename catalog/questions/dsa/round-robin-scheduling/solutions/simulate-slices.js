/**
 * @param {number[]} arrival
 * @param {number[]} burst
 * @param {number} quantum
 * @return {number[]}
 */
function roundRobin(arrival, burst, quantum) {
    const n = arrival.length;
    const order = Array.from({length: n}, (_, i) => i);
    order.sort((a, b) => arrival[a] - arrival[b] || a - b);
    const remaining = burst.slice();
    const done = new Array(n).fill(0);
    const line = [];
    let head = 0;
    let now = 0;
    let p = 0;
    while (p < n || head < line.length) {
        if (head === line.length) {
            now = Math.max(now, arrival[order[p]]);
        }
        while (p < n && arrival[order[p]] <= now) {
            line.push(order[p++]);
        }
        const i = line[head++];
        const run = Math.min(quantum, remaining[i]);
        const start = now;
        now = start + run;
        remaining[i] -= run;
        while (p < n && arrival[order[p]] <= now) {
            line.push(order[p++]);
        }
        if (remaining[i] > 0) {
            line.push(i);
        } else {
            done[i] = now;
        }
    }
    return done;
}
