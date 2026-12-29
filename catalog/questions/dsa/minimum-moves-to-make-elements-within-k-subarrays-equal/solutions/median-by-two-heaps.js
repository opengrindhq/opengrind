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
    // The smaller and the larger half of the block. Entries are [key, index, version]. low stores negated values,
    // so its largest value is on top.
    const low = new MinHeap(), high = new MinHeap();
    const side = new Array(n).fill(0);        // which half each index is in: 0 = low, 1 = high
    const inside = new Array(n).fill(false);  // whether each index is in the block now
    const version = new Array(n).fill(0);     // how often each index was placed: only its newest entry counts
    const sizes = [0, 0];                     // how many numbers of the block are in each half
    const sums = [0, 0];                      // and what they add up to
    const heapOf = (which) => (which === 0 ? low : high);

    // Throws away entries that no longer count, until the top is one that does.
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
    // low holds half of the block, rounded up.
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

    // cost[start]: the fewest moves that make the block starting there equal.
    const cost = new Array(n - x + 1).fill(0);
    for (let i = 0; i < n; i++) {
        const gone = i - x;  // the index that leaves the block
        clean(1);
        inside[i] = true;
        // A new value joins the larger half only when it is above the smallest value there.
        place(i, high.size > 0 && nums[i] > high.peek()[0] ? 1 : 0);
        if (gone >= 0) {
            inside[gone] = false;
            sizes[side[gone]]--;
            sums[side[gone]] -= nums[gone];
        }
        rebalance();
        if (i >= x - 1) {
            clean(0);
            const median = -low.peek()[0];
            const up = median * sizes[0] - sums[0];    // moves that raise the smaller half
            const down = sums[1] - median * sizes[1];  // moves that lower the larger half
            cost[i - x + 1] = up + down;
        }
    }

    // best[end]: the fewest moves for the blocks chosen so far, all inside the first `end` numbers.
    let best = new Array(n + 1).fill(0);
    for (let used = 1; used <= k; used++) {
        const cur = new Array(n + 1).fill(Infinity);
        for (let end = x; end <= n; end++) {
            // Leave number end - 1 out, or end a block there and put the others in front of it.
            cur[end] = Math.min(cur[end - 1], best[end - x] + cost[end - x]);
        }
        best = cur;
    }
    return best[n];
}
