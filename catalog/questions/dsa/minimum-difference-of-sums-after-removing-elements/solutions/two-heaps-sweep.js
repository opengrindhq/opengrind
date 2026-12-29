class MinHeap {
    constructor(items = []) {
        this.a = [];
        for (const x of items) this.push(x);
    }

    push(x) {
        const a = this.a;
        a.push(x);
        let i = a.length - 1;
        while (i > 0) {
            const p = (i - 1) >> 1;
            if (a[p] <= a[i]) break;
            [a[p], a[i]] = [a[i], a[p]];
            i = p;
        }
    }

    pop() {
        const a = this.a;
        const top = a[0];
        const last = a.pop();
        if (a.length > 0) {
            a[0] = last;
            let i = 0;
            for (;;) {
                const l = 2 * i + 1;
                const r = l + 1;
                let m = i;
                if (l < a.length && a[l] < a[m]) m = l;
                if (r < a.length && a[r] < a[m]) m = r;
                if (m === i) break;
                [a[m], a[i]] = [a[i], a[m]];
                i = m;
            }
        }
        return top;
    }
}

function minimumDifference(nums) {
    const n = nums.length / 3;
    // A cut k puts the first k values on its left and the rest on its right, for k from n to 2n.
    // left[k]: sum of the n smallest values before the cut.
    const left = new Array(2 * n + 1).fill(0);
    const keep = new MinHeap(nums.slice(0, n).map((x) => -x)); // negated, so the largest value held is in front
    let low = nums.slice(0, n).reduce((s, x) => s + x, 0);
    left[n] = low;
    for (let k = n + 1; k <= 2 * n; k++) {
        const value = nums[k - 1];
        keep.push(-value);
        const dropped = -keep.pop();
        low += value - dropped;
        left[k] = low;
    }
    // right[k]: sum of the n largest values after the cut.
    const right = new Array(2 * n + 1).fill(0);
    const big = new MinHeap(nums.slice(2 * n));
    let high = nums.slice(2 * n).reduce((s, x) => s + x, 0);
    right[2 * n] = high;
    for (let k = 2 * n - 1; k >= n; k--) {
        const value = nums[k];
        big.push(value);
        const dropped = big.pop();
        high += value - dropped;
        right[k] = high;
    }
    let best = Infinity;
    for (let k = n; k <= 2 * n; k++) {
        const gap = left[k] - right[k];
        best = Math.min(best, gap);
    }
    return best;
}
