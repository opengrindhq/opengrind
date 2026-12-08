function selectionSort(arr) {
    const n = arr.length;
    for (let i = 0; i + 1 < n; i++) {
        let smallest = i;
        for (let j = i + 1; j < n; j++) {
            if (arr[j] < arr[smallest]) smallest = j;
        }
        const temp = arr[i];
        arr[i] = arr[smallest];
        arr[smallest] = temp;
    }
}
