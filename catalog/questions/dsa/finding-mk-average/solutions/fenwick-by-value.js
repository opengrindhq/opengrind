const LIMIT = 100000;  // the largest value a number can take

class MKAverage {
    constructor(m, k) {
        this.m = m;
        this.k = k;
        this.window = [];
        this.head = 0;  // the window is a queue: window[head] is the oldest number
        this.total = 0;
        this.counts = new Array(LIMIT + 1).fill(0);  // Fenwick tree: how many numbers per range
        this.sums = new Array(LIMIT + 1).fill(0);    // Fenwick tree: the sum of those numbers
    }

    update(value, change) {
        for (let i = value; i <= LIMIT; i += i & -i) {
            this.counts[i] += change;
            this.sums[i] += change * value;
        }
    }

    sumSmallest(c) {
        let pos = 0, count = 0, sum = 0;
        for (let step = 1 << 16; step > 0; step >>= 1) {
            const nxt = pos + step;
            if (nxt <= LIMIT && count + this.counts[nxt] < c) {
                pos = nxt;
                count += this.counts[nxt];
                sum += this.sums[nxt];
            }
        }
        return sum + (c - count) * (pos + 1);
    }

    addElement(num) {
        this.window.push(num);
        this.total += num;
        this.update(num, 1);
        if (this.window.length - this.head > this.m) {
            const old = this.window[this.head++];
            this.total -= old;
            this.update(old, -1);
        }
    }

    calculateMKAverage() {
        if (this.window.length - this.head < this.m) return -1;
        const small = this.sumSmallest(this.k);
        const large = this.total - this.sumSmallest(this.m - this.k);
        return Math.floor((this.total - small - large) / (this.m - 2 * this.k));
    }
}
