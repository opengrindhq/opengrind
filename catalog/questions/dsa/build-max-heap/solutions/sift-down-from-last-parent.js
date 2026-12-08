function buildMaxHeap(arr) {
    const n = arr.length;
    for (let start = Math.floor(n / 2) - 1; start >= 0; start--) {
        let i = start;
        while (true) {
            let largest = i;
            const left = 2 * i + 1, right = 2 * i + 2;
            if (left < n && arr[left] > arr[largest]) largest = left;
            if (right < n && arr[right] > arr[largest]) largest = right;
            if (largest === i) break;
            [arr[i], arr[largest]] = [arr[largest], arr[i]];
            i = largest;
        }
    }
}
