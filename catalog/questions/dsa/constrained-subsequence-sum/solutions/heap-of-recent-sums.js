// A binary heap of [sum, position] pairs, the largest sum on top.
class MaxHeap {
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
        const items = this.items;
        let at = items.length;
        items.push(item);
        while (at > 0) {
            const parent = (at - 1) >> 1;
            if (items[parent][0] >= item[0]) break;
            items[at] = items[parent];
            at = parent;
        }
        items[at] = item;
    }

    pop() {
        const items = this.items;
        const top = items[0];
        const last = items.pop();
        if (items.length > 0) {
            let at = 0;
            while (true) {
                let child = 2 * at + 1;
                if (child >= items.length) break;
                if (child + 1 < items.length && items[child + 1][0] > items[child][0]) child++;
                if (items[child][0] <= last[0]) break;
                items[at] = items[child];
                at = child;
            }
            items[at] = last;
        }
        return top;
    }
}

/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function constrainedSubsetSum(nums, k) {
    const bestEnding = []; // bestEnding[i]: the largest sum of a valid subsequence whose last pick is i
    const heap = new MaxHeap();
    let answer = nums[0];
    for (let i = 0; i < nums.length; i++) {
        const start = Math.max(0, i - k); // the furthest earlier pick in reach
        while (heap.size > 0 && heap.peek()[1] < start) {
            heap.pop(); // it is out of reach for good
        }
        // A negative sum is never carried: starting fresh is better.
        const carried = heap.size > 0 ? Math.max(0, heap.peek()[0]) : 0;
        bestEnding.push(nums[i] + carried);
        answer = Math.max(answer, bestEnding[i]);
        heap.push([bestEnding[i], i]);
    }
    return answer;
}
