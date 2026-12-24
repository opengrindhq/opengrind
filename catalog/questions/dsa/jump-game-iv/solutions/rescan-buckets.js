function minJumps(arr) {
    const n = arr.length;
    const byValue = new Map();
    for (let at = 0; at < n; at++) {
        if (!byValue.has(arr[at])) byValue.set(arr[at], []);
        byValue.get(arr[at]).push(at);
    }
    const dist = new Array(n).fill(-1); // fewest jumps to each index; -1 means not reached yet
    dist[0] = 0;
    const queue = [0];
    for (let head = 0; head < queue.length; head++) {
        const i = queue[head];
        const group = byValue.get(arr[i]);
        if (i === n - 1) return dist[i];
        for (const j of [i - 1, i + 1]) {
            if (j >= 0 && j < n && dist[j] < 0) {
                dist[j] = dist[i] + 1;
                queue.push(j);
            }
        }
        // Every index reads its whole group again, even the members already reached.
        for (const j of group) {
            if (dist[j] < 0) {
                dist[j] = dist[i] + 1;
                queue.push(j);
            }
        }
    }
    return -1;
}
