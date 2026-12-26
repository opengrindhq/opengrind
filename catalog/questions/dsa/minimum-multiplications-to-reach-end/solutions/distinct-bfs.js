/**
 * @param {number[]} arr
 * @param {number} start
 * @param {number} end
 * @return {number}
 */
function minMultiplications(arr, start, end) {
    if (start === end) return 0;
    const multipliers = [...new Set(arr)];
    const dist = new Array(100000).fill(-1);
    dist[start] = 0;
    const queue = [start];
    for (let head = 0; head < queue.length; head++) {
        const value = queue[head];
        for (const m of multipliers) {
            const nxt = (value * m) % 100000;
            if (dist[nxt] === -1) {
                dist[nxt] = dist[value] + 1;
                if (nxt === end) return dist[nxt];
                queue.push(nxt);
            }
        }
    }
    return -1;
}
