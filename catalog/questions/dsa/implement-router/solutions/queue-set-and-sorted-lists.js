class Router {
    constructor(memoryLimit) {
        this.memoryLimit = memoryLimit;
        this.queue = [];         // stored packets, oldest first; front marks the next one to leave
        this.front = 0;
        this.stored = new Set(); // the same packets, for duplicate checks
        this.times = new Map();  // per destination: timestamps in arrival order, so sorted
        this.head = new Map();   // per destination: how many of those timestamps have left
    }

    addPacket(source, destination, timestamp) {
        const key = `${source},${destination},${timestamp}`;
        if (this.stored.has(key)) return false;
        if (this.queue.length - this.front >= this.memoryLimit) this.removeOldest();
        this.queue.push([source, destination, timestamp]);
        this.stored.add(key);
        if (!this.times.has(destination)) {
            this.times.set(destination, []);
            this.head.set(destination, 0);
        }
        this.times.get(destination).push(timestamp);
        return true;
    }

    forwardPacket() {
        if (this.front === this.queue.length) return [];
        return this.removeOldest();
    }

    getCount(destination, startTime, endTime) {
        const own = this.times.get(destination);
        if (own === undefined) return 0;
        const gone = this.head.get(destination);
        const first = lowerBound(own, gone, startTime);  // first time still stored that is in the range
        const after = upperBound(own, gone, endTime);    // first time past the range
        return after - first;
    }

    removeOldest() {
        const p = this.queue[this.front++];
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
