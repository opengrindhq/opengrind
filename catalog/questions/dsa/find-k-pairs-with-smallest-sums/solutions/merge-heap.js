/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @param {number} k
 * @return {number[][]}
 */
function kSmallestPairs(nums1, nums2, k) {
    // A small binary min-heap of [sum, i, j] entries.
    const heap = [];
    const less = (a, b) => a[0] < b[0];
    const push = (entry) => {
        heap.push(entry);
        let c = heap.length - 1;
        while (c > 0) {
            const p = (c - 1) >> 1;
            if (!less(heap[c], heap[p])) break;
            [heap[c], heap[p]] = [heap[p], heap[c]];
            c = p;
        }
    };
    const pop = () => {
        const top = heap[0];
        const last = heap.pop();
        if (heap.length > 0) {
            heap[0] = last;
            let p = 0;
            for (;;) {
                const l = 2 * p + 1, r = l + 1;
                let m = p;
                if (l < heap.length && less(heap[l], heap[m])) m = l;
                if (r < heap.length && less(heap[r], heap[m])) m = r;
                if (m === p) break;
                [heap[p], heap[m]] = [heap[m], heap[p]];
                p = m;
            }
        }
        return top;
    };
    // Each row i pairs nums1[i] with nums2 in order. Only the front of each row competes.
    const firsts = nums1.slice(0, k).map((u) => u + nums2[0]);
    for (let i = 0; i < firsts.length; i++) {
        push([firsts[i], i, 0]);
    }
    const result = [];
    while (heap.length > 0 && result.length < k) {
        const [, i, j] = pop();
        result.push([nums1[i], nums2[j]]);
        if (j + 1 < nums2.length) {
            const following = nums1[i] + nums2[j + 1];
            push([following, i, j + 1]);
        }
    }
    return result;
}
