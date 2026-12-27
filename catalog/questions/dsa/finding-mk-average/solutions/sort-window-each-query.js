class MKAverage {
    constructor(m, k) {
        this.m = m;
        this.k = k;
        this.window = [];
        this.head = 0;  // the window is a queue: window[head] is the oldest number
    }

    addElement(num) {
        this.window.push(num);
        if (this.window.length - this.head > this.m) this.head++;
    }

    calculateMKAverage() {
        if (this.window.length - this.head < this.m) return -1;
        const ordered = this.window.slice(this.head).sort((a, b) => a - b);
        const kept = ordered.slice(this.k, this.m - this.k);
        let middle = 0;
        for (const num of kept) middle += num;
        return Math.floor(middle / kept.length);
    }
}
