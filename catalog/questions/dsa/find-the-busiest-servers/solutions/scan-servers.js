/**
 * @param {number} k
 * @param {number[]} arrival
 * @param {number[]} load
 * @return {number[]}
 */
function busiestServers(k, arrival, load) {
    const freeAt = new Array(k).fill(0); // the moment each server is free again
    const handled = new Array(k).fill(0);
    for (let i = 0; i < arrival.length; i++) {
        const start = i % k;
        let server = -1; // nobody has taken it yet
        for (let step = 0; step < k; step++) {
            const candidate = (start + step) % k;
            if (freeAt[candidate] <= arrival[i]) {
                server = candidate;
                break;
            }
        }
        if (server === -1) continue; // every server is busy: dropped
        const finish = arrival[i] + load[i];
        freeAt[server] = finish;
        handled[server]++;
    }
    const best = handled.reduce((a, b) => Math.max(a, b), 0);
    const busiest = [];
    for (let s = 0; s < k; s++) if (handled[s] === best) busiest.push(s);
    return busiest;
}
