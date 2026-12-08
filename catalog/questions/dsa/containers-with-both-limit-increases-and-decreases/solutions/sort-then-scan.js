/**
 * @param {number[]} container
 * @param {number[]} timestamp
 * @param {number[]} limit
 * @return {number}
 */
function countMixedContainers(container, timestamp, limit) {
    const n = container.length;
    const order = Array.from({ length: n }, (_, i) => i);
    order.sort((a, b) => container[a] - container[b] || timestamp[a] - timestamp[b]);
    let count = 0;
    let i = 0;
    while (i < n) {
        const cid = container[order[i]];
        let rose = false, fell = false;
        let j = i;
        while (j < n && container[order[j]] === cid) {
            if (j > i) {
                const prev = limit[order[j - 1]];
                const cur = limit[order[j]];
                if (cur > prev) rose = true;
                else if (cur < prev) fell = true;
            }
            j++;
        }
        if (rose && fell) count++;
        i = j;
    }
    return count;
}
