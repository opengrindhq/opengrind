/**
 * @param {number[]} nums
 * @param {number[][]} queries
 * @return {number}
 */
function maxRemoval(nums, queries) {
    const n = nums.length;
    const starts = Array.from({ length: n }, () => []);
    for (const [left, right] of queries) {
        starts[left].push(right);
    }
    // Max-heap of right ends for the queries that have started and are not chosen yet.
    const heap = [];
    const push = (value) => {
        heap.push(value);
        let i = heap.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (heap[parent] >= heap[i]) break;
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
                const left = 2 * i + 1, right = left + 1;
                let largest = i;
                if (left < heap.length && heap[left] > heap[largest]) largest = left;
                if (right < heap.length && heap[right] > heap[largest]) largest = right;
                if (largest === i) break;
                [heap[largest], heap[i]] = [heap[i], heap[largest]];
                i = largest;
            }
        }
        return top;
    };
    // ends[k] counts the chosen queries whose coverage stops just before index k.
    const ends = new Array(n + 1).fill(0);
    let active = 0, chosen = 0;
    for (let i = 0; i < n; i++) {
        for (const right of starts[i]) push(right);
        active -= ends[i];
        let need = nums[i] - active;
        while (need > 0) {
            while (heap.length > 0 && heap[0] < i) pop();
            if (heap.length === 0) return -1;
            const furthest = pop();
            chosen++;
            active++;
            ends[furthest + 1]++;
            need--;
        }
    }
    return queries.length - chosen;
}
