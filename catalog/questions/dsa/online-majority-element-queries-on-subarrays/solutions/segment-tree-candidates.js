class MajorityChecker {
    /**
     * @param {number[]} arr
     */
    constructor(arr) {
        this.size = 1;
        while (this.size < arr.length) this.size *= 2;
        // Each node holds a candidate value and a count from pairing off different values inside its range.
        this.value = new Array(2 * this.size).fill(0);
        this.count = new Array(2 * this.size).fill(0);
        this.positions = new Map();
        arr.forEach((x, i) => {
            this.value[this.size + i] = x;
            this.count[this.size + i] = 1;
            if (!this.positions.has(x)) this.positions.set(x, []);
            this.positions.get(x).push(i);
        });
        for (let node = this.size - 1; node >= 1; node--) this.pull(node);
    }

    pull(node) {
        const acc = [this.value[2 * node], this.count[2 * node]];
        MajorityChecker.absorb(acc, this.value[2 * node + 1], this.count[2 * node + 1]);
        this.value[node] = acc[0];
        this.count[node] = acc[1];
    }

    // Pairs the candidate in acc with (v, c): equal values add up, and different values cancel one each.
    static absorb(acc, v, c) {
        if (c === 0) return;
        if (acc[1] === 0) {
            acc[0] = v;
            acc[1] = c;
        } else if (acc[0] === v) {
            acc[1] += c;
        } else if (acc[1] >= c) {
            acc[1] -= c;
        } else {
            acc[0] = v;
            acc[1] = c - acc[1];
        }
    }

    /**
     * @param {number} left
     * @param {number} right
     * @param {number} threshold
     * @return {number}
     */
    query(left, right, threshold) {
        const acc = [0, 0];
        let lo = left + this.size, hi = right + this.size + 1;
        while (lo < hi) {
            if (lo & 1) {
                MajorityChecker.absorb(acc, this.value[lo], this.count[lo]);
                lo++;
            }
            if (hi & 1) {
                hi--;
                MajorityChecker.absorb(acc, this.value[hi], this.count[hi]);
            }
            lo >>= 1;
            hi >>= 1;
        }
        const pos = this.positions.get(acc[0]);
        if (!pos) return -1;
        const occurrences = lowerBound(pos, right + 1) - lowerBound(pos, left);
        return occurrences >= threshold ? acc[0] : -1;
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
