/**
 * @param {number[]} coins
 * @param {number} k
 * @return {number}
 */
function findKthSmallest(coins, k) {
    // The heap holds the next multiple of each coin, so its smallest entry is the next amount to make.
    const heap = [];
    const push = (entry) => {
        heap.push(entry);
        let i = heap.length - 1;
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (heap[parent][0] <= heap[i][0]) break;
            [heap[parent], heap[i]] = [heap[i], heap[parent]];
            i = parent;
        }
    };
    const pop = () => {
        const top = heap[0];
        const end = heap.pop();
        if (heap.length > 0) {
            heap[0] = end;
            let i = 0;
            while (true) {
                let child = 2 * i + 1;
                if (child >= heap.length) break;
                if (child + 1 < heap.length && heap[child + 1][0] < heap[child][0]) child++;
                if (heap[i][0] <= heap[child][0]) break;
                [heap[i], heap[child]] = [heap[child], heap[i]];
                i = child;
            }
        }
        return top;
    };

    for (const coin of coins) push([coin, coin]);
    let last = 0;
    let taken = 0;
    while (true) {
        const [value, coin] = pop();
        const following = value + coin;
        push([following, coin]);
        if (value !== last) { // an amount two coins share comes out twice in a row
            taken++;
            last = value;
            if (taken === k) return value;
        }
    }
}
