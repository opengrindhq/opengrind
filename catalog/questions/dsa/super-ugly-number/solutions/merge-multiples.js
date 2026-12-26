/**
 * @param {number} n
 * @param {number[]} primes
 * @return {number}
 */
function nthSuperUglyNumber(n, primes) {
    const ugly = [1];
    const pointer = new Array(primes.length).fill(0);
    // [candidate value, prime index], smallest candidate first.
    const heap = new MinHeap((a, b) => a[0] < b[0]);
    for (let j = 0; j < primes.length; j++) heap.push([primes[j], j]);
    while (ugly.length < n) {
        const value = heap.peek()[0];
        ugly.push(value);
        // Several primes can reach the same value; each of them moves on, so the value is listed once.
        while (heap.size > 0 && heap.peek()[0] === value) {
            const [, j] = heap.pop();
            pointer[j]++;
            const product = ugly[pointer[j]] * primes[j];
            heap.push([product, j]);
        }
    }
    return ugly[n - 1];
}

class MinHeap {
    constructor(less) {
        this.items = [];
        this.less = less;
    }

    get size() {
        return this.items.length;
    }

    peek() {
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
        const top = a[0];
        const last = a.pop();
        if (a.length > 0) {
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
        return top;
    }
}
