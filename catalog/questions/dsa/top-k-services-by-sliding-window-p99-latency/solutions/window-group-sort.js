/**
 * @param {number[]} timestamps
 * @param {string[]} services
 * @param {number[]} latencies
 * @param {number} k
 * @return {string[]}
 */
function topKServices(timestamps, services, latencies, k) {
    let latest = timestamps[0];
    for (const t of timestamps) latest = Math.max(latest, t);
    const cutoff = latest - 3600;
    const groups = new Map();
    for (let i = 0; i < timestamps.length; i++) {
        if (timestamps[i] > cutoff) {
            if (!groups.has(services[i])) groups.set(services[i], []);
            groups.get(services[i]).push(latencies[i]);
        }
    }
    const p99 = new Map();
    for (const [name, values] of groups) {
        values.sort((a, b) => a - b);
        const rank = Math.floor((99 * values.length + 99) / 100);
        p99.set(name, values[rank - 1]);
    }
    const names = [...p99.keys()];
    names.sort((a, b) => p99.get(a) !== p99.get(b) ? p99.get(b) - p99.get(a) : (a < b ? -1 : a > b ? 1 : 0));
    const top = names.slice(0, k);
    return top;
}
