class RecentCounter {
    constructor() {
        this.times = [];
        this.head = 0;  // index of the oldest time still in range
    }

    ping(t) {
        this.times.push(t);
        while (this.times[this.head] < t - 3000) this.head++;
        return this.times.length - this.head;
    }
}
