// JavaScript has no built-in heap, so this keeps a small binary min-heap of [negatedHeight, rightEdge] pairs.
class MinHeap {
    constructor() {
        this.a = [];
    }

    top() {
        return this.a[0];
    }

    static less(p, q) {
        return p[0] < q[0] || (p[0] === q[0] && p[1] < q[1]);
    }

    push(v) {
        const a = this.a;
        a.push(v);
        let i = a.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (!MinHeap.less(a[i], a[parent])) break;
            [a[i], a[parent]] = [a[parent], a[i]];
            i = parent;
        }
    }

    pop() {
        const a = this.a;
        const last = a.pop();
        if (a.length === 0) return;
        a[0] = last;
        let i = 0;
        for (;;) {
            const l = 2 * i + 1, r = l + 1;
            let smallest = i;
            if (l < a.length && MinHeap.less(a[l], a[smallest])) smallest = l;
            if (r < a.length && MinHeap.less(a[r], a[smallest])) smallest = r;
            if (smallest === i) return;
            [a[smallest], a[i]] = [a[i], a[smallest]];
            i = smallest;
        }
    }
}

function getSkyline(buildings) {
    const events = [];  // [x, negated height, right edge]
    for (const [left, right, height] of buildings) {
        events.push([left, -height, right]);
        events.push([right, 0, 0]);
    }
    events.sort((p, q) => p[0] - q[0] || p[1] - q[1]);
    const heap = new MinHeap();
    heap.push([0, Infinity]);  // the ground never ends
    const keys = [];
    for (const [x, negHeight, right] of events) {
        while (heap.top()[1] <= x) heap.pop();
        if (negHeight !== 0) heap.push([negHeight, right]);
        const height = -heap.top()[0];
        const last = keys.length - 1;
        if (last >= 0 && keys[last][1] === height) continue;
        // Never two points at one x. In this order the first edge at x already settles the height.
        if (last >= 0 && keys[last][0] === x) {
            keys[last][1] = height;
            if (last > 0 && keys[last - 1][1] === height) keys.pop();
        } else {
            keys.push([x, height]);
        }
    }
    return keys;
}
