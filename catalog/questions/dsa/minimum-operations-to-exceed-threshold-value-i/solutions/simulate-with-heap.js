// JavaScript has no built-in heap, so this moves one value down until both values under it are at least as big.
function siftDown(heap, start) {
    let parent = start;
    while (2 * parent + 1 < heap.length) {
        let child = 2 * parent + 1;
        if (child + 1 < heap.length && heap[child + 1] < heap[child]) {
            child++;
        }
        if (heap[parent] <= heap[child]) {
            return;
        }
        [heap[parent], heap[child]] = [heap[child], heap[parent]];
        parent = child;
    }
}

function minOperations(nums, k) {
    const heap = [...nums];
    for (let i = Math.floor(heap.length / 2) - 1; i >= 0; i--) {
        siftDown(heap, i);
    }
    let operations = 0;
    while (heap.length > 0 && heap[0] < k) {
        const last = heap.pop();
        if (heap.length > 0) {
            heap[0] = last;
            siftDown(heap, 0);
        }
        operations++;
    }
    return operations;
}
