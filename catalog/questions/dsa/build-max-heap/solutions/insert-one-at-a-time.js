function buildMaxHeap(arr) {
    for (let i = 1; i < arr.length; i++) {
        // arr[0..i-1] is already a max-heap. The value at i joins it at the bottom.
        let j = i;
        while (j > 0) {
            const parent = Math.floor((j - 1) / 2);
            if (arr[parent] >= arr[j]) break;
            [arr[parent], arr[j]] = [arr[j], arr[parent]];
            j = parent;
        }
    }
}
