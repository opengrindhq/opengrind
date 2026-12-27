class MajorityChecker {
    /**
     * @param {number[]} arr
     */
    constructor(arr) {
        this.size = 1;
        while (this.size < arr.length) this.size *= 2;
        // Each node keeps what is left of its stretch after pairing off different values:
        // one value, and how many extra copies of it. The children of a node are 2 * node and 2 * node + 1.
        this.value = new Array(2 * this.size).fill(0);
        this.extra = new Array(2 * this.size).fill(0);
        // Where each value appears, in increasing order.
        this.positions = new Map();
        arr.forEach((x, i) => {
            this.value[this.size + i] = x;
            this.extra[this.size + i] = 1;
            if (!this.positions.has(x)) this.positions.set(x, []);
            this.positions.get(x).push(i);
        });
        for (let node = this.size - 1; node >= 1; node--) this.pull(node);
    }

    // Fills a node from its two children.
    pull(node) {
        const a = 2 * node, b = 2 * node + 1;
        [this.value[node], this.extra[node]] = MajorityChecker.merge(
            this.value[a], this.extra[a], this.value[b], this.extra[b]);
    }

    // Equal values add up. Different values cancel one for one, and the larger side keeps the rest.
    static merge(v1, e1, v2, e2) {
        if (e1 === 0) return [v2, e2];
        if (e2 === 0) return [v1, e1];
        if (v1 === v2) return [v1, e1 + e2];
        if (e1 >= e2) return [v1, e1 - e2];
        return [v2, e2 - e1];
    }

    /**
     * @param {number} left
     * @param {number} right
     * @param {number} threshold
     * @return {number}
     */
    query(left, right, threshold) {
        let candidate = 0, candidateExtra = 0;
        let lo = left + this.size, hi = right + this.size + 1;
        // Climb from the leaves. Take a node whole when its parent would reach outside the window.
        while (lo < hi) {
            if (lo % 2 === 1) {
                const taken = lo;
                [candidate, candidateExtra] = MajorityChecker.merge(
                    candidate, candidateExtra, this.value[taken], this.extra[taken]);
                lo++;
            }
            if (hi % 2 === 1) {
                hi--;
                const taken = hi;
                [candidate, candidateExtra] = MajorityChecker.merge(
                    candidate, candidateExtra, this.value[taken], this.extra[taken]);
            }
            lo = Math.floor(lo / 2);
            hi = Math.floor(hi / 2);
        }
        // No other value can reach the threshold, so counting this one settles it.
        const pos = this.positions.get(candidate) || [];
        const first = lowerBound(pos, left);
        const past = lowerBound(pos, right + 1);
        const occurrences = past - first;
        return occurrences >= threshold ? candidate : -1;
    }
}

// The first index whose value is at least target.
function lowerBound(xs, target) {
    let lo = 0, hi = xs.length;
    while (lo < hi) {
        const mid = (lo + hi) >> 1;
        if (xs[mid] < target) {
            lo = mid + 1;
        } else {
            hi = mid;
        }
    }
    return lo;
}
