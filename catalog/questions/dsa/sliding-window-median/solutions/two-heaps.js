/**
 * Binary heap ordered by `before`: before(a, b) is true when a belongs above b.
 */
class Heap {
    constructor(before) {
        this.items = [];
        this.before = before;
    }
    get size() {
        return this.items.length;
    }
    top() {
        return this.items[0];
    }
    push(item) {
        const a = this.items;
        a.push(item);
        let i = a.length - 1;
        while (i > 0) {
            const p = (i - 1) >> 1;
            if (!this.before(a[i], a[p])) break;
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
                let best = i;
                if (l < a.length && this.before(a[l], a[best])) best = l;
                if (r < a.length && this.before(a[r], a[best])) best = r;
                if (best === i) break;
                [a[i], a[best]] = [a[best], a[i]];
                i = best;
            }
        }
        return top;
    }
}

function medianSlidingWindow(nums, k) {
    // Entries are [value, index]. low holds the smaller half (max on top), high the larger half (min on top).
    const low = new Heap((p, q) => p[0] > q[0]);
    const high = new Heap((p, q) => p[0] < q[0]);
    const side = new Array(nums.length).fill(0); // which heap each index is in: 0 = low, 1 = high
    let lowLive = 0; // how many numbers of the window are in low
    const out = [];
    for (let i = 0; i < nums.length; i++) {
        const x = nums[i];
        const left = Math.max(0, i - k + 1); // the window is left..i
        const gone = i - k; // the index that just left the window
        if (gone >= 0 && side[gone] === 0) lowLive--;
        // An entry whose index has left the window stays buried until it reaches a top. Drop it there.
        while (low.size && low.top()[1] < left) low.pop();
        while (high.size && high.top()[1] < left) high.pop();
        if (lowLive > 0 && x <= low.top()[0]) {
            low.push([x, i]);
            side[i] = 0;
            lowLive++;
        } else {
            high.push([x, i]);
            side[i] = 1;
        }
        const want = (Math.min(i + 1, k) + 1) >> 1; // low holds the extra number of an odd window
        for (;;) {
            while (low.size && low.top()[1] < left) low.pop();
            while (high.size && high.top()[1] < left) high.pop();
            if (lowLive > want) {
                const entry = low.pop();
                lowLive--;
                high.push(entry);
                const moved = entry[1];
                side[moved] = 1;
            } else if (lowLive < want) {
                const entry = high.pop();
                low.push(entry);
                lowLive++;
                const moved = entry[1];
                side[moved] = 0;
            } else {
                break;
            }
        }
        if (i >= k - 1) {
            const median = k % 2 === 1 ? low.top()[0] : (low.top()[0] + high.top()[0]) / 2;
            out.push(median);
        }
    }
    return out;
}
