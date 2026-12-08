class Router {
    constructor(memoryLimit) {
        this.limit = memoryLimit;
        this.fifo = [];          // stored packets, oldest first; front marks the next one to leave
        this.front = 0;
        this.stored = new Set(); // the same packets, for duplicate checks
        this.times = new Map();  // per destination: timestamps in arrival order, so sorted
        this.head = new Map();   // per destination: how many of those timestamps have left
    }

    addPacket(source, destination, timestamp) {
        const key = `${source},${destination},${timestamp}`;
        if (this.stored.has(key)) return false;
        if (this.fifo.length - this.front >= this.limit) this.removeOldest();
        this.fifo.push([source, destination, timestamp]);
        this.stored.add(key);
        if (!this.times.has(destination)) {
            this.times.set(destination, []);
            this.head.set(destination, 0);
        }
        this.times.get(destination).push(timestamp);
        return true;
    }

    forwardPacket() {
        if (this.front === this.fifo.length) return [];
        return this.removeOldest();
    }

    getCount(destination, startTime, endTime) {
        const t = this.times.get(destination);
        if (t === undefined) return 0;
        const h = this.head.get(destination);
        return upperBound(t, h, endTime) - lowerBound(t, h, startTime);
    }

    removeOldest() {
        const p = this.fifo[this.front++];
        this.stored.delete(`${p[0]},${p[1]},${p[2]}`);
        this.head.set(p[1], this.head.get(p[1]) + 1);
        return p;
    }
}

// First index at or after from whose value is at least x.
function lowerBound(t, from, x) {
    let lo = from, hi = t.length;
    while (lo < hi) {
        const mid = (lo + hi) >> 1;
        if (t[mid] < x) lo = mid + 1; else hi = mid;
    }
    return lo;
}

// First index at or after from whose value is greater than x.
function upperBound(t, from, x) {
    let lo = from, hi = t.length;
    while (lo < hi) {
        const mid = (lo + hi) >> 1;
        if (t[mid] <= x) lo = mid + 1; else hi = mid;
    }
    return lo;
}
