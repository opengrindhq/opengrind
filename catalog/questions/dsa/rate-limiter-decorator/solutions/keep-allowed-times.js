class RateLimiter {
    constructor(maxCalls, window) {
        this.maxCalls = maxCalls;
        this.window = window;
        this.times = [];
        this.head = 0;
    }

    allow(time) {
        while (this.head < this.times.length && this.times[this.head] <= time - this.window) this.head++;
        if (this.times.length - this.head < this.maxCalls) {
            this.times.push(time);
            return true;
        }
        return false;
    }
}
