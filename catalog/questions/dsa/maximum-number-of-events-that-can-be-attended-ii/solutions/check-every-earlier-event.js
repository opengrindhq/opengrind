/**
 * @param {number[][]} events
 * @param {number} k
 * @return {number}
 */
function maxValue(events, k) {
    const ordered = [...events].sort((a, b) => a[1] - b[1]);
    const n = ordered.length;
    let prev = new Array(n + 1).fill(0);  // prev[b]: best total from the first b events, with one fewer pick
    for (let count = 1; count <= k; count++) {
        const cur = new Array(n + 1).fill(0);
        for (let i = 0; i < n; i++) {
            const [start, end, value] = ordered[i];
            let box = 0;  // box 0 is no events, so this event would stand alone
            for (let j = 0; j < i; j++) {
                if (ordered[j][1] < start && prev[j + 1] >= prev[box]) {
                    box = j + 1;
                }
            }
            const earlier = prev[box];  // best total that can come before this event
            const take = value + earlier;
            const skip = cur[i];
            cur[i + 1] = Math.max(take, skip);
        }
        prev = cur;
    }
    return prev[n];
}
