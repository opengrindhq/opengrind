// JavaScript has no built-in heap, so this keeps a small binary heap in an array.
// `less(a, b)` is true when a must come out of the heap before b.
class Heap {
    constructor(less) {
        this.a = [];
        this.less = less;
    }

    get size() {
        return this.a.length;
    }

    peek() {
        return this.a[0];
    }

    push(x) {
        const h = this.a;
        h.push(x);
        let i = h.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (!this.less(h[i], h[parent])) break;
            [h[parent], h[i]] = [h[i], h[parent]];
            i = parent;
        }
    }

    pop() {
        const h = this.a;
        const top = h[0];
        const last = h.pop();
        if (h.length > 0) {
            h[0] = last;
            let i = 0;
            for (;;) {
                const l = 2 * i + 1, r = l + 1;
                let best = i;
                if (l < h.length && this.less(h[l], h[best])) best = l;
                if (r < h.length && this.less(h[r], h[best])) best = r;
                if (best === i) break;
                [h[best], h[i]] = [h[i], h[best]];
                i = best;
            }
        }
        return top;
    }
}

// True when place x ranks above place y.
function ranksAbove(x, y) {
    if (x.score !== y.score) return x.score > y.score;
    return x.name < y.name;
}

class SORTracker {
    constructor() {
        // top holds the best k places after k queries, with the worst of them on top.
        this.top = new Heap((x, y) => ranksAbove(y, x));
        // rest holds every other place, with the best of them on top.
        this.rest = new Heap((x, y) => ranksAbove(x, y));
    }

    /**
     * @param {string} name
     * @param {number} score
     * @return {void}
     */
    add(name, score) {
        // The new place joins the best side, and the worst place there crosses to the rest.
        this.top.push({name, score});
        const moved = this.top.pop();
        this.rest.push(moved);
    }

    /**
     * @return {string}
     */
    get() {
        // The best of the rest crosses to the best side, which now ends at the position asked for.
        const best = this.rest.pop();
        this.top.push(best);
        return this.top.peek().name;
    }
}
