/**
 * @param {number[][]} nums
 * @return {number[]}
 */
function smallestRange(nums) {
    // A binary min-heap of [value, list index, position] entries, ordered by value.
    const heap = [];
    const less = (a, b) => a[0] < b[0];
    const push = (entry) => {
        heap.push(entry);
        let i = heap.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (!less(heap[i], heap[parent])) break;
            [heap[i], heap[parent]] = [heap[parent], heap[i]];
            i = parent;
        }
    };
    // Replaces the smallest entry and restores the heap order.
    const replaceTop = (entry) => {
        heap[0] = entry;
        let i = 0;
        for (;;) {
            const l = 2 * i + 1, r = l + 1;
            let smallest = i;
            if (l < heap.length && less(heap[l], heap[smallest])) smallest = l;
            if (r < heap.length && less(heap[r], heap[smallest])) smallest = r;
            if (smallest === i) return;
            [heap[i], heap[smallest]] = [heap[smallest], heap[i]];
            i = smallest;
        }
    };

    let high = nums[0][0];
    for (let i = 0; i < nums.length; i++) {
        push([nums[i][0], i, 0]);
        high = Math.max(high, nums[i][0]);
    }
    // [width, low, high] of the narrowest range so far.
    let best = null;
    for (;;) {
        const [low, i, j] = heap[0];
        const width = high - low;
        if (best === null || width < best[0] || (width === best[0] && low < best[1])) {
            best = [width, low, high];
        }
        if (j + 1 === nums[i].length) break;
        const nxt = nums[i][j + 1];
        high = Math.max(high, nxt);
        replaceTop([nxt, i, j + 1]);
    }
    return [best[1], best[2]];
}
