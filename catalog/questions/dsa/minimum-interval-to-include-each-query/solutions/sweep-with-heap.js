function minInterval(intervals, queries) {
    // A binary min-heap ordered by the given less-than test.
    const makeHeap = (less) => {
        const items = [];
        return {
            size: () => items.length,
            top: () => items[0],
            push(item) {
                items.push(item);
                let i = items.length - 1;
                while (i > 0) {
                    const parent = (i - 1) >> 1;
                    if (!less(items[i], items[parent])) break;
                    [items[i], items[parent]] = [items[parent], items[i]];
                    i = parent;
                }
            },
            pop() {
                const top = items[0];
                const last = items.pop();
                if (items.length > 0) {
                    items[0] = last;
                    let i = 0;
                    for (;;) {
                        const left = 2 * i + 1;
                        const right = left + 1;
                        let smallest = i;
                        if (left < items.length && less(items[left], items[smallest])) smallest = left;
                        if (right < items.length && less(items[right], items[smallest])) smallest = right;
                        if (smallest === i) break;
                        [items[i], items[smallest]] = [items[smallest], items[i]];
                        i = smallest;
                    }
                }
                return top;
            },
        };
    };

    const byStart = intervals.map((iv) => iv.slice()).sort((a, b) => a[0] - b[0]);
    const order = queries.map((_, i) => i).sort((a, b) => queries[a] - queries[b]);
    // [size, right] of the intervals that have started by the current query, smallest size on top.
    const openHeap = makeHeap((a, b) => a[0] < b[0] || (a[0] === b[0] && a[1] < b[1]));
    const answers = new Array(queries.length).fill(-1);
    let p = 0;
    for (const i of order) {
        const q = queries[i];
        while (p < byStart.length && byStart[p][0] <= q) {
            const [left, right] = byStart[p];
            const size = right - left + 1;
            openHeap.push([size, right]);
            p++;
        }
        // An interval that ended before q cannot contain any later query, so drop it.
        while (openHeap.size() > 0 && openHeap.top()[1] < q) openHeap.pop();
        if (openHeap.size() > 0) {
            const smallest = openHeap.top()[0];
            answers[i] = smallest;
        }
    }
    return answers;
}
