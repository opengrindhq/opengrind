/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function kSum(nums, k) {
    const n = nums.length;
    let total = 0;
    const values = [];
    for (const x of nums) {
        if (x > 0) total += x;
        const cost = Math.abs(x); // what the largest sum loses if we change our mind about x
        values.push(cost);
    }
    values.sort((a, b) => a - b);
    // Each heap entry is [drop, index of the largest value in the drop]; the empty drop comes first.
    const heap = [];
    const push = (item) => {
        heap.push(item);
        let c = heap.length - 1;
        while (c > 0) {
            const p = (c - 1) >> 1;
            if (heap[p][0] <= heap[c][0]) break;
            [heap[p], heap[c]] = [heap[c], heap[p]];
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
                let s = p;
                if (l < heap.length && heap[l][0] < heap[s][0]) s = l;
                if (r < heap.length && heap[r][0] < heap[s][0]) s = r;
                if (s === p) break;
                [heap[p], heap[s]] = [heap[s], heap[p]];
                p = s;
            }
        }
        return top;
    };
    push([0, -1]);
    let answer = total;
    for (let step = 0; step < k; step++) {
        const [drop, i] = pop();
        answer = total - drop;
        if (i + 1 < n) {
            const value = values[i + 1];
            const added = drop + value;
            push([added, i + 1]);
            if (i >= 0) {
                const swapped = drop - values[i] + value;
                push([swapped, i + 1]);
            }
        }
    }
    return answer;
}
