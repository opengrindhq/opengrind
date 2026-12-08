class MinHeap {
    constructor() {
        this.items = [];
    }

    get size() {
        return this.items.length;
    }

    peek() {
        return this.items[0];
    }

    push(item) {
        const a = this.items;
        a.push(item);
        let i = a.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (a[parent][0] <= a[i][0]) break;
            [a[parent], a[i]] = [a[i], a[parent]];
            i = parent;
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
                const l = 2 * i + 1, r = l + 1;
                let m = i;
                if (l < a.length && a[l][0] < a[m][0]) m = l;
                if (r < a.length && a[r][0] < a[m][0]) m = r;
                if (m === i) break;
                [a[m], a[i]] = [a[i], a[m]];
                i = m;
            }
        }
        return top;
    }
}

function minMoves(nums, x, k) {
    const n = nums.length;
    // Each block value sits in the lower heap (stored negated, so its top is the largest low value) or the
    // upper heap. Entries are [key, index, version]; a stale entry is skipped when it surfaces.
    const low = new MinHeap(), high = new MinHeap();
    const version = new Array(n).fill(0), side = new Array(n).fill(0), inside = new Array(n).fill(false);
    const sizes = [0, 0], sums = [0, 0];
    const heapOf = (which) => (which === 0 ? low : high);

    const clean = (want) => {
        const heap = heapOf(want);
        while (heap.size > 0) {
            const [, idx, ver] = heap.peek();
            if (inside[idx] && side[idx] === want && version[idx] === ver) return;
            heap.pop();
        }
    };
    const place = (idx, want) => {
        version[idx]++;
        side[idx] = want;
        const v = nums[idx];
        heapOf(want).push([want === 0 ? -v : v, idx, version[idx]]);
        sizes[want]++;
        sums[want] += v;
    };
    const rebalance = () => {
        const half = Math.floor((sizes[0] + sizes[1] + 1) / 2);
        while (sizes[0] > half) {
            clean(0);
            const [, idx] = low.pop();
            sizes[0]--;
            sums[0] -= nums[idx];
            place(idx, 1);
        }
        while (sizes[0] < half) {
            clean(1);
            const [, idx] = high.pop();
            sizes[1]--;
            sums[1] -= nums[idx];
            place(idx, 0);
        }
    };

    const cost = new Array(n - x + 1).fill(0);
    for (let i = 0; i < n; i++) {
        clean(1);
        inside[i] = true;
        // A new value joins the upper half only when it is above the smallest value there.
        place(i, high.size > 0 && nums[i] > high.peek()[0] ? 1 : 0);
        if (i >= x) {
            const j = i - x;
            inside[j] = false;
            sizes[side[j]]--;
            sums[side[j]] -= nums[j];
        }
        rebalance();
        if (i >= x - 1) {
            clean(0);
            const median = -low.peek()[0];
            cost[i - x + 1] = (median * sizes[0] - sums[0]) + (sums[1] - median * sizes[1]);
        }
    }

    const INF = 2 ** 62;
    let best = new Array(n + 1).fill(0);
    for (let t = 0; t < k; t++) {
        const cur = new Array(n + 1);
        let run = INF;
        for (let i = 0; i <= n; i++) {
            if (i >= x) run = Math.min(run, best[i - x] + cost[i - x]);
            cur[i] = run;
        }
        best = cur;
    }
    return best[n];
}
