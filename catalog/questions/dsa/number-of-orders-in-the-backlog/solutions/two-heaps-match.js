/**
 * A small binary heap. `less(a, b)` says whether a belongs above b.
 */
class Heap {
    constructor(less) {
        this.items = [];
        this.less = less;
    }

    get size() {
        return this.items.length;
    }

    top() {
        return this.items[0];
    }

    push(x) {
        const a = this.items;
        a.push(x);
        let i = a.length - 1;
        while (i > 0) {
            const p = (i - 1) >> 1;
            if (!this.less(a[i], a[p])) break;
            [a[i], a[p]] = [a[p], a[i]];
            i = p;
        }
    }

    pop() {
        const a = this.items;
        const last = a.pop();
        if (a.length === 0) return;
        a[0] = last;
        let i = 0;
        for (;;) {
            const l = 2 * i + 1;
            const r = l + 1;
            let m = i;
            if (l < a.length && this.less(a[l], a[m])) m = l;
            if (r < a.length && this.less(a[r], a[m])) m = r;
            if (m === i) break;
            [a[i], a[m]] = [a[m], a[i]];
            i = m;
        }
    }
}

/**
 * @param {number[][]} orders
 * @return {number}
 */
function getNumberOfBacklogOrders(orders) {
    const MOD = 1000000007;
    const amount = [];
    const buy = new Heap((x, y) => x.price > y.price);
    const sell = new Heap((x, y) => x.price < y.price);
    for (const [price, count0, kind] of orders) {
        let count = count0;
        if (kind === 0) {
            while (count > 0 && sell.size > 0) {
                const best = sell.top().price; // the cheapest sell
                if (best > price) break;
                const i = sell.top().batch;
                const take = Math.min(count, amount[i]);
                count -= take;
                amount[i] -= take;
                if (amount[i] === 0) sell.pop();
            }
            if (count > 0) {
                amount.push(count);
                buy.push({ price, batch: amount.length - 1 });
            }
        } else {
            while (count > 0 && buy.size > 0) {
                const best = buy.top().price; // the highest buy
                if (best < price) break;
                const i = buy.top().batch;
                const take = Math.min(count, amount[i]);
                count -= take;
                amount[i] -= take;
                if (amount[i] === 0) buy.pop();
            }
            if (count > 0) {
                amount.push(count);
                sell.push({ price, batch: amount.length - 1 });
            }
        }
    }
    let total = 0;
    for (const a of amount) total += a;
    return total % MOD;
}
