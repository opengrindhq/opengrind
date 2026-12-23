/**
 * @param {number} k
 * @param {number[]} arrival
 * @param {number[]} load
 * @return {number[]}
 */
function busiestServers(k, arrival, load) {
    // Fenwick tree over server numbers 1..k, counting the free servers.
    const tree = new Array(k + 1).fill(0);
    for (let i = 1; i <= k; i++) tree[i] = i & -i;
    let top = 1;
    while (top * 2 <= k) top *= 2;

    const update = (i, delta) => {
        for (; i <= k; i += i & -i) tree[i] += delta;
    };
    const prefix = (i) => {
        let total = 0;
        for (; i > 0; i -= i & -i) total += tree[i];
        return total;
    };
    const kthFree = (rank) => {
        let pos = 0;
        for (let step = top; step > 0; step >>= 1) {
            if (pos + step <= k && tree[pos + step] < rank) {
                pos += step;
                rank -= tree[pos];
            }
        }
        return pos + 1;
    };

    // Min-heap of [finish time, server].
    const heap = [];
    const push = (item) => {
        heap.push(item);
        let at = heap.length - 1;
        while (at > 0) {
            const parent = (at - 1) >> 1;
            if (heap[parent][0] <= heap[at][0]) break;
            [heap[parent], heap[at]] = [heap[at], heap[parent]];
            at = parent;
        }
    };
    const pop = () => {
        const top1 = heap[0];
        const last = heap.pop();
        if (heap.length > 0) {
            heap[0] = last;
            let at = 0;
            for (;;) {
                const left = 2 * at + 1, right = left + 1;
                let least = at;
                if (left < heap.length && heap[left][0] < heap[least][0]) least = left;
                if (right < heap.length && heap[right][0] < heap[least][0]) least = right;
                if (least === at) break;
                [heap[least], heap[at]] = [heap[at], heap[least]];
                at = least;
            }
        }
        return top1;
    };

    const handled = new Array(k).fill(0);
    for (let i = 0; i < arrival.length; i++) {
        const start = i % k;
        const t = arrival[i];
        while (heap.length > 0 && heap[0][0] <= t) {
            const [, done] = pop();
            update(done + 1, 1);
        }
        if (heap.length === k) continue; // dropped: nobody takes it
        const before = prefix(start); // free servers numbered below the preferred one
        // Skip those, or wrap to the lowest free server when none lies ahead.
        const pick = k - heap.length > before ? before + 1 : 1;
        const server = kthFree(pick) - 1;
        update(server + 1, -1);
        const finish = t + load[i];
        push([finish, server]);
        handled[server]++;
    }

    const best = handled.reduce((a, b) => Math.max(a, b), 0);
    const busiest = [];
    for (let s = 0; s < k; s++) if (handled[s] === best) busiest.push(s);
    return busiest;
}
