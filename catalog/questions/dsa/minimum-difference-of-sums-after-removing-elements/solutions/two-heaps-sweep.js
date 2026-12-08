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
    const left = new Array(2 * n + 1).fill(0);
    const keep = new MinHeap(nums.slice(0, n).map((x) => -x));
    let total = nums.slice(0, n).reduce((s, x) => s + x, 0);
    left[n] = total;
    for (let k = n; k < 2 * n; k++) {
        keep.push(-nums[k]);
        total += nums[k] + keep.pop();
        left[k + 1] = total;
    }
    const right = new Array(2 * n + 1).fill(0);
    const big = new MinHeap(nums.slice(2 * n));
    total = nums.slice(2 * n).reduce((s, x) => s + x, 0);
    right[2 * n] = total;
    for (let k = 2 * n - 1; k >= n; k--) {
        big.push(nums[k]);
        total += nums[k] - big.pop();
        right[k] = total;
    }
    let best = Infinity;
    for (let k = n; k <= 2 * n; k++) best = Math.min(best, left[k] - right[k]);
    return best;
}
