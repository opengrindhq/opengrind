/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @param {number} k
 * @return {number[]}
 */
function findMaxSum(nums1, nums2, k) {
    const n = nums1.length;
    const order = Array.from({length: n}, (_, i) => i).sort((a, b) => nums1[a] - nums1[b]);
    const answer = new Array(n).fill(0);

    // A small binary min-heap holding the k largest nums2 values seen so far.
    const heap = [];
    const push = (value) => {
        heap.push(value);
        let i = heap.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (heap[parent] <= heap[i]) break;
            [heap[parent], heap[i]] = [heap[i], heap[parent]];
            i = parent;
        }
    };
    const pop = () => {
        const top = heap[0];
        const last = heap.pop();
        if (heap.length > 0) {
            heap[0] = last;
            let i = 0;
            for (;;) {
                const left = 2 * i + 1;
                const right = left + 1;
                let smallest = i;
                if (left < heap.length && heap[left] < heap[smallest]) smallest = left;
                if (right < heap.length && heap[right] < heap[smallest]) smallest = right;
                if (smallest === i) break;
                [heap[smallest], heap[i]] = [heap[i], heap[smallest]];
                i = smallest;
            }
        }
        return top;
    };

    let total = 0;
    let pos = 0;
    while (pos < n) {
        const limit = nums1[order[pos]];
        let end = pos;
        while (end < n && nums1[order[end]] === limit) end++;
        const group = order.slice(pos, end);
        // A group reads the total before adding its own values, since equal nums1 values are not smaller.
        for (const i of group) answer[i] = total;
        for (const i of group) {
            const value = nums2[i];
            push(value);
            total += value;
            if (heap.length > k) {
                const dropped = pop();
                total -= dropped;
            }
        }
        pos = end;
    }
    return answer;
}
