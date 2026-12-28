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
        this.priceOf = new Map(); // stock -> its newest price
        this.count = new Map(); // price -> how many stocks hold it now
        this.prices = []; // the prices in count, lowest first
    }

    update(name, price) {
        // Take the stock off its old price before it joins the new one.
        if (this.priceOf.has(name)) {
            const old = this.priceOf.get(name);
            const left = this.count.get(old) - 1;
            if (left === 0) {
                this.count.delete(old);
                this.prices.splice(lowerBound(this.prices, old), 1);
            } else {
                this.count.set(old, left);
            }
        }
        this.priceOf.set(name, price);
        if (this.count.has(price)) {
            this.count.set(price, this.count.get(price) + 1);
        } else {
            this.count.set(price, 1);
            this.prices.splice(lowerBound(this.prices, price), 0, price);
        }
    }

    query(k) {
        let total = 0;
        let left = k;
        for (let i = this.prices.length - 1; i >= 0 && left > 0; i--) {
            const p = this.prices[i];
            const held = this.count.get(p);
            const take = Math.min(held, left);
            total += p * take;
            left -= take;
        }
        return total;
    }
}
