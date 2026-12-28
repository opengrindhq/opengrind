function sortTwoRuns(arr) {
    const n = arr.length;
    let split = n;
    for (let at = 1; at < n; at++) {
        const previous = arr[at - 1];
        if (arr[at] < previous) {
            split = at;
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
