const LIMIT = 100000;  // the largest value a number can take

class MKAverage {
    constructor(m, k) {
        this.m = m;
        this.k = k;
        this.window = [];
        this.head = 0;  // the window is a queue: window[head] is the oldest number
        this.total = 0;
        this.counts = new Array(LIMIT + 1).fill(0);  // Fenwick tree: how many of the window's numbers each block holds
        this.sums = new Array(LIMIT + 1).fill(0);    // Fenwick tree: what those numbers add up to
    }

    update(value, change) {
        const worth = change * value;
        for (let i = value; i <= LIMIT; i += i & -i) {
            this.counts[i] += change;
            this.sums[i] += worth;
        }
    }

    sumSmallest(c) {
        // Take every block that keeps the count below c. The next value fills the places left.
        let pos = 0, count = 0, taken = 0;
        for (let step = 1 << 16; step > 0; step >>= 1) {
            const nxt = pos + step;
            if (nxt <= LIMIT && count + this.counts[nxt] < c) {
                count += this.counts[nxt];
                taken += this.sums[nxt];
                pos = nxt;
            }
        }
        const value = pos + 1;
        const rest = (c - count) * value;
        const smallest = taken + rest;
        return smallest;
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
        const middle = this.total - small - large;
        const kept = this.m - 2 * this.k;
        return Math.floor(middle / kept);
    }
}
