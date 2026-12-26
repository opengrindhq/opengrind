/**
 * @param {number[]} inventory
 * @param {number} orders
 * @return {number}
 */
function maxProfit(inventory, orders) {
    // A max-heap in a plain array: no item is larger than its parent.
    const heap = [...inventory];
    const siftDown = (i) => {
        for (;;) {
            const left = 2 * i + 1, right = left + 1;
            let biggest = i;
            if (left < heap.length && heap[left] > heap[biggest]) biggest = left;
            if (right < heap.length && heap[right] > heap[biggest]) biggest = right;
            if (biggest === i) return;
            [heap[biggest], heap[i]] = [heap[i], heap[biggest]];
            i = biggest;
        }
    };
    for (let i = (heap.length >> 1) - 1; i >= 0; i--) siftDown(i);

    let total = 0;
    for (let sale = 0; sale < orders; sale++) {
        const top = heap[0];
        total = (total + top) % 1000000007;  // a plain number loses digits past 2^53
        heap[0] = top - 1;  // pop and push in one move
        siftDown(0);
    }
    return total;
}
