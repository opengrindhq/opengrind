class RecentCounter {
    constructor() {
        this.recent = [];  // times in the order they came
        this.head = 0;  // index of the oldest time still in range; times before it have been dropped
    }

    ping(t) {
        const start = t - 3000;  // the oldest time that still counts
        this.recent.push(t);
        while (this.recent[this.head] < start) this.head++;
        const count = this.recent.length - this.head;
        return count;
    }
}
