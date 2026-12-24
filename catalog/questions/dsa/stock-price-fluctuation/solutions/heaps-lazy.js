class StockPrice {
    constructor() {
        this.prices = new Map();  // timestamp -> price, the only up-to-date record
        this.latest = 0;          // the largest timestamp recorded so far
        // Heaps of [price, timestamp]. Entries may be outdated and are skipped when they reach the top.
        this.high = [];           // largest price on top
        this.low = [];            // smallest price on top
    }

    update(timestamp, price) {
        this.prices.set(timestamp, price);
        this.latest = Math.max(this.latest, timestamp);
        StockPrice.push(this.high, [price, timestamp], StockPrice.higher);
        StockPrice.push(this.low, [price, timestamp], StockPrice.lower);
    }

    current() {
        return this.prices.get(this.latest);
    }

    maximum() {
        while (this.prices.get(this.high[0][1]) !== this.high[0][0]) {
            StockPrice.pop(this.high, StockPrice.higher);
        }
        return this.high[0][0];
    }

    minimum() {
        while (this.prices.get(this.low[0][1]) !== this.low[0][0]) {
            StockPrice.pop(this.low, StockPrice.lower);
        }
        return this.low[0][0];
    }

    static higher(a, b) {
        return a[0] > b[0];
    }

    static lower(a, b) {
        return a[0] < b[0];
    }

    // `before(a, b)` says that a belongs nearer the top than b.
    static push(h, item, before) {
        h.push(item);
        let i = h.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (!before(h[i], h[parent])) break;
            [h[parent], h[i]] = [h[i], h[parent]];
            i = parent;
        }
    }

    static pop(h, before) {
        const top = h[0];
        const last = h.pop();
        if (h.length > 0) {
            h[0] = last;
            let i = 0;
            for (;;) {
                const l = 2 * i + 1, r = l + 1;
                let best = i;
                if (l < h.length && before(h[l], h[best])) best = l;
                if (r < h.length && before(h[r], h[best])) best = r;
                if (best === i) break;
                [h[best], h[i]] = [h[i], h[best]];
                i = best;
            }
        }
        return top;
    }
}
