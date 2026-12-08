function kthLargestLevelSum(root, k) {
    const totals = [];
    let level = [root];
    while (level.length > 0) {
        let total = 0;
        const next = [];
        for (const node of level) {
            total += node.val;
            if (node.left !== null) next.push(node.left);
            if (node.right !== null) next.push(node.right);
        }
        totals.push(total);
        level = next;
    }
    if (totals.length < k) return -1;

    // A binary min-heap in an array: heap[0] is the smallest of the k largest totals seen so far.
    const heap = [];
    const push = (x) => {
        heap.push(x);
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
                const left = 2 * i + 1, right = left + 1;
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

    for (const total of totals) {
        if (heap.length < k) {
            push(total);
        } else if (total > heap[0]) {
            pop();
            push(total);
        }
    }
    return heap[0];
}
