// A small binary heap; `less` decides which of two items goes on top.
class MinHeap {
    constructor(less) {
        this.items = [];
        this.less = less;
    }

    get size() {
        return this.items.length;
    }

    peek() {
        return this.items[0];
    }

    push(x) {
        const a = this.items;
        a.push(x);
        let i = a.length - 1;
        while (i > 0) {
            const p = (i - 1) >> 1;
            if (!this.less(a[i], a[p])) break;
            [a[i], a[p]] = [a[p], a[i]];
            i = p;
        }
    }

    pop() {
        const a = this.items;
        const top = a[0];
        const last = a.pop();
        if (a.length > 0) {
            a[0] = last;
            let i = 0;
            for (;;) {
                const l = 2 * i + 1;
                const r = l + 1;
                let m = i;
                if (l < a.length && this.less(a[l], a[m])) m = l;
                if (r < a.length && this.less(a[r], a[m])) m = r;
                if (m === i) break;
                [a[i], a[m]] = [a[m], a[i]];
                i = m;
            }
        }
        return top;
    }
}

/**
 * @param {number} n
 * @param {number} k
 * @param {number[][]} time
 * @return {number}
 */
function findCrossingTime(n, k, time) {
    // Sorting by left + right keeps ties in index order, so the largest index is the least efficient worker.
    const workers = [...time].sort((a, b) => (a[0] + a[2]) - (b[0] + b[2]));
    const waitingLeft = new MinHeap((x, y) => x > y);
    for (let w = 0; w < k; w++) waitingLeft.push(w);
    const waitingRight = new MinHeap((x, y) => x > y);
    const picking = new MinHeap((x, y) => x[0] < y[0]);
    const putting = new MinHeap((x, y) => x[0] < y[0]);
    let t = 0;
    let toPick = n;
    let arrived = 0;
    for (;;) {
        while (putting.size && putting.peek()[0] <= t) waitingLeft.push(putting.pop()[1]);
        while (picking.size && picking.peek()[0] <= t) waitingRight.push(picking.pop()[1]);
        if (waitingRight.size) {
            const w = waitingRight.pop();
            t += workers[w][2];
            arrived += 1;
            const ready = t + workers[w][3];
            if (arrived === n) return t;
            putting.push([ready, w]);
        } else if (waitingLeft.size && toPick > 0) {
            const w = waitingLeft.pop();
            t += workers[w][0];
            toPick -= 1;
            const ready = t + workers[w][1];
            picking.push([ready, w]);
        } else {
            // The bridge stays free until the next worker finishes a step.
            let nextFinish = -1;
            if (picking.size) nextFinish = picking.peek()[0];
            if (putting.size && (nextFinish < 0 || putting.peek()[0] < nextFinish)) nextFinish = putting.peek()[0];
            t = nextFinish;
        }
    }
}
