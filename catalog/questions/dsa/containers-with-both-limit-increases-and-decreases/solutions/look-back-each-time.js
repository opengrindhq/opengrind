/**
 * @param {number[]} container
 * @param {number[]} timestamp
 * @param {number[]} limit
 * @return {number}
 */
function countMixedContainers(container, timestamp, limit) {
    const n = container.length;
    const risen = new Set();
    const fallen = new Set();
    for (let i = 0; i < n; i++) {
        let before = -1;
        for (let j = 0; j < n; j++) {
            if (container[j] === container[i] && timestamp[j] < timestamp[i]) {
                if (before === -1 || timestamp[j] > timestamp[before]) before = j;
            }
        }
        if (before !== -1) {
            if (limit[i] > limit[before]) risen.add(container[i]);
            else if (limit[i] < limit[before]) fallen.add(container[i]);
        }
    }
    const both = new Set();
    for (const cid of risen) {
        if (fallen.has(cid)) both.add(cid);
    }
    return both.size;
}
