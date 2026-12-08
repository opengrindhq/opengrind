class StockPrice {
    constructor() {
        this.prices = new Map();  // timestamp -> price, the only up-to-date record
        this.latest = 0;          // the largest timestamp recorded so far
        // Heaps of [key, timestamp], smallest key on top. The high heap stores negated prices.
        // Entries may be outdated and are skipped when they reach the top.
        this.high = [];
        this.low = [];
    }

    update(timestamp, price) {
        this.prices.set(timestamp, price);
        this.latest = Math.max(this.latest, timestamp);
        StockPrice.push(this.high, [-price, timestamp]);
        StockPrice.push(this.low, [price, timestamp]);
    }

    current() {
        return this.prices.get(this.latest);
    }

    maximum() {
        while (this.prices.get(this.high[0][1]) !== -this.high[0][0]) {
            StockPrice.pop(this.high);
        }
        return -this.high[0][0];
    }

    minimum() {
        while (this.prices.get(this.low[0][1]) !== this.low[0][0]) {
            StockPrice.pop(this.low);
        }
        return this.low[0][0];
    }

    static push(h, item) {
        h.push(item);
        let i = h.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (h[parent][0] <= h[i][0]) break;
            [h[parent], h[i]] = [h[i], h[parent]];
            i = parent;
        }
    }

    static pop(h) {
        const top = h[0];
        const last = h.pop();
        if (h.length > 0) {
            h[0] = last;
            let i = 0;
            for (;;) {
                const l = 2 * i + 1, r = l + 1;
                let smallest = i;
                if (l < h.length && h[l][0] < h[smallest][0]) smallest = l;
                if (r < h.length && h[r][0] < h[smallest][0]) smallest = r;
                if (smallest === i) break;
                [h[smallest], h[i]] = [h[i], h[smallest]];
                i = smallest;
            }
        }
        return top;
    }
}
