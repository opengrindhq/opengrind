function lowerBound(arr, x) {
    let lo = 0, hi = arr.length;
    while (lo < hi) {
        const mid = (lo + hi) >> 1;
        if (arr[mid] < x) {
            lo = mid + 1;
        } else {
            hi = mid;
        }
    }
    return lo;
}

class StockBoard {
    constructor() {
        this.priceOf = new Map();
        this.counts = new Map();
        this.prices = [];
    }

    update(name, price) {
        if (this.priceOf.has(name)) {
            const old = this.priceOf.get(name);
            const left = this.counts.get(old) - 1;
            if (left === 0) {
                this.counts.delete(old);
                this.prices.splice(lowerBound(this.prices, old), 1);
            } else {
                this.counts.set(old, left);
            }
        }
        this.priceOf.set(name, price);
        if (this.counts.has(price)) {
            this.counts.set(price, this.counts.get(price) + 1);
        } else {
            this.counts.set(price, 1);
            this.prices.splice(lowerBound(this.prices, price), 0, price);
        }
    }

    query(k) {
        let total = 0;
        let left = k;
        for (let i = this.prices.length - 1; i >= 0 && left > 0; i--) {
            const p = this.prices[i];
            const take = Math.min(this.counts.get(p), left);
            total += p * take;
            left -= take;
        }
        return total;
    }
}
