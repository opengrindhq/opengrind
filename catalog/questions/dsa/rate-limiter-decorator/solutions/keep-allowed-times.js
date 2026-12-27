class RateLimiter {
    constructor(maxCalls, window) {
        this.maxCalls = maxCalls;
        this.window = window;
        this.times = [];
        this.head = 0;
    }

    allow(time) {
        const cutoff = time - this.window;
        while (this.head < this.times.length && this.times[this.head] <= cutoff) this.head++;
        const inWindow = this.times.length - this.head;
        if (inWindow < this.maxCalls) {
            this.times.push(time);
            return true;
        }
        return false;
    }
}
