/**
 * @param {number[]} costs
 * @param {number} k
 * @param {number} candidates
 * @return {number}
 */
function totalCost(costs, k, candidates) {
    const n = costs.length;
    // [cost, position] for the candidates at each end: cheapest first, then earliest.
    const order = (a, b) => a[0] < b[0] || (a[0] === b[0] && a[1] < b[1]);
    const left = new MinHeap(order);
    const right = new MinHeap(order);
    // Workers from lo to hi are not yet in either group.
    let lo = 0;
    let hi = n - 1;
    while (left.size < candidates && lo <= hi) {
        left.push([costs[lo], lo]);
        lo++;
    }
    while (right.size < candidates && lo <= hi) {
        right.push([costs[hi], hi]);
        hi--;
    }
    let total = 0;
    for (let session = 0; session < k; session++) {
        const fromRight = right.size > 0 && (left.size === 0 || order(right.peek(), left.peek()));
        let cost;
        // Refill only the end that was used, from the workers not yet in a group.
        if (fromRight) {
            cost = right.pop()[0];
            if (lo <= hi) {
                right.push([costs[hi], hi]);
                hi--;
            }
        } else {
            cost = left.pop()[0];
            if (lo <= hi) {
                left.push([costs[lo], lo]);
                lo++;
            }
        }
        total += cost;
    }
    return total;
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
