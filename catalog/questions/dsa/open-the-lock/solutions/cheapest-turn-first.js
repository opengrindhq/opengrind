/**
 * @param {string[]} deadends
 * @param {string} target
 * @return {number}
 */
function openLock(deadends, target) {
    const blocked = new Set(deadends);
    if (blocked.has("0000")) return -1;
    const best = new Map([["0000", 0]]);
    const heap = [[0, "0000"]];
    while (heap.length > 0) {
        const [cost, code] = heapPop(heap);
        if (code === target) return cost;
        if (cost > best.get(code)) continue;  // a cheaper route to this code was already found
        for (let wheel = 0; wheel < 4; wheel++) {
            const digit = Number(code[wheel]);
            for (const step of [1, 9]) {  // one turn up, or one turn down (9 steps up, wrapping past 0)
                const nxt = code.slice(0, wheel) + String((digit + step) % 10) + code.slice(wheel + 1);
                if (blocked.has(nxt)) continue;
                if (cost + 1 < (best.get(nxt) ?? Infinity)) {
                    best.set(nxt, cost + 1);
                    heapPush(heap, [cost + 1, nxt]);
                }
            }
        }
    }
    return -1;
}

// A min-heap on the first item of each entry: the parent of i is at (i - 1) >> 1.
function heapPush(heap, entry) {
    let i = heap.length;
    heap.push(entry);
    while (i > 0) {
        const parent = (i - 1) >> 1;
        if (heap[parent][0] <= entry[0]) break;
        heap[i] = heap[parent];
        i = parent;
    }
    heap[i] = entry;
}

function heapPop(heap) {
    const top = heap[0];
    const last = heap.pop();
    if (heap.length === 0) return top;
    let i = 0;
    while (2 * i + 1 < heap.length) {
        let child = 2 * i + 1;
        if (child + 1 < heap.length && heap[child + 1][0] < heap[child][0]) child++;
        if (heap[child][0] >= last[0]) break;
        heap[i] = heap[child];
        i = child;
    }
    heap[i] = last;
    return top;
}
