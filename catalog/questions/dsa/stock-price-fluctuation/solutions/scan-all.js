class StockPrice {
    constructor() {
        this.prices = new Map();  // timestamp -> price
    }

    update(timestamp, price) {
        this.prices.set(timestamp, price);
    }

    current() {
        let latest = 0;
        for (const timestamp of this.prices.keys()) latest = Math.max(latest, timestamp);
        return this.prices.get(latest);
    }

    maximum() {
        let highest = -Infinity;
        for (const price of this.prices.values()) highest = Math.max(highest, price);
        return highest;
    }

    minimum() {
        let lowest = Infinity;
        for (const price of this.prices.values()) lowest = Math.min(lowest, price);
        return lowest;
    }
}
