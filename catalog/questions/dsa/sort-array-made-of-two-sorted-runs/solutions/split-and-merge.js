function sortTwoRuns(arr) {
    const n = arr.length;
    let split = n;
    for (let i = 1; i < n; i++) {
        if (arr[i] < arr[i - 1]) {
            split = i;
            break;
        }
    }
    const first = arr.slice(0, split);
    const second = arr.slice(split);
    let i = 0, j = 0, k = 0;
    while (i < first.length && j < second.length) {
        if (first[i] <= second[j]) arr[k++] = first[i++];
        else arr[k++] = second[j++];
    }
    while (i < first.length) arr[k++] = first[i++];
    while (j < second.length) arr[k++] = second[j++];
}
