// JavaScript has no built-in heap, so this keeps a small binary min-heap ordered by cmp.
class MinHeap {
    constructor(cmp) {
        this.items = [];
        this.cmp = cmp;
    }

    get size() {
        return this.items.length;
    }

    push(x) {
        const h = this.items;
        h.push(x);
        let i = h.length - 1;
        while (i > 0) {
            const p = (i - 1) >> 1;
            if (this.cmp(h[p], h[i]) <= 0) break;
            [h[p], h[i]] = [h[i], h[p]];
            i = p;
        }
    }

    pop() {
        const h = this.items;
        const top = h[0];
        const last = h.pop();
        if (h.length > 0) {
            h[0] = last;
            let i = 0;
            for (;;) {
                const l = 2 * i + 1, r = l + 1;
                let m = i;
                if (l < h.length && this.cmp(h[l], h[m]) < 0) m = l;
                if (r < h.length && this.cmp(h[r], h[m]) < 0) m = r;
                if (m === i) break;
                [h[m], h[i]] = [h[i], h[m]];
                i = m;
            }
        }
        return top;
    }
}

// Compares arrays element by element: price first, then shop, then movie.
const lexical = (a, b) => {
    for (let i = 0; i < a.length; i++) {
        if (a[i] !== b[i]) return a[i] - b[i];
    }
    return 0;
};

class MovieRentingSystem {
    /**
     * @param {number} n
     * @param {number[][]} entries
     */
    constructor(n, entries) {
        this.price = new Map();  // key -> price
        this.rented = new Set();
        this.inAvailable = new Set();
        this.inRented = new Set();
        this.available = new Map();  // movie -> heap of [price, shop]; an entry may be stale
        this.rentedHeap = new MinHeap(lexical);  // heap of [price, shop, movie]; stale entries are dropped at the top
        for (const [shop, movie, price] of entries) {
            const k = this.key(shop, movie);
            this.price.set(k, price);
            if (!this.available.has(movie)) this.available.set(movie, new MinHeap(lexical));
            this.available.get(movie).push([price, shop]);
            this.inAvailable.add(k);
        }
    }

    key(shop, movie) {
        return shop * 10001 + movie;
    }

    /**
     * @param {number} movie
     * @return {number[]}
     */
    search(movie) {
        const heap = this.available.get(movie);
        const found = [];
        while (heap && heap.size > 0 && found.length < 5) {
            const top = heap.pop();
            const k = this.key(top[1], movie);
            const isRented = this.rented.has(k);
            if (isRented) {
                this.inAvailable.delete(k);
                continue;
            }
            found.push(top);
        }
        if (heap) {
            for (const f of found) heap.push(f);
        }
        return found.map((f) => f[1]);
    }

    /**
     * @param {number} shop
     * @param {number} movie
     * @return {void}
     */
    rent(shop, movie) {
        const k = this.key(shop, movie);
        this.rented.add(k);
        if (!this.inRented.has(k)) {
            this.inRented.add(k);
            this.rentedHeap.push([this.price.get(k), shop, movie]);
        }
    }

    /**
     * @param {number} shop
     * @param {number} movie
     * @return {void}
     */
    drop(shop, movie) {
        const k = this.key(shop, movie);
        this.rented.delete(k);
        if (!this.inAvailable.has(k)) {
            this.inAvailable.add(k);
            this.available.get(movie).push([this.price.get(k), shop]);
        }
    }

    /**
     * @return {number[][]}
     */
    report() {
        const found = [];
        while (this.rentedHeap.size > 0 && found.length < 5) {
            const top = this.rentedHeap.pop();
            const k = this.key(top[1], top[2]);
            const isFree = !this.rented.has(k);
            if (isFree) {
                this.inRented.delete(k);
                continue;
            }
            found.push(top);
        }
        for (const f of found) this.rentedHeap.push(f);
        return found.map((f) => [f[1], f[2]]);
    }
}
