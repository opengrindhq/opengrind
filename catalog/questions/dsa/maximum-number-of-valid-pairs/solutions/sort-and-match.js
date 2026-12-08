function maxValidPairs(arr1, arr2, d) {
    const a = [...arr1].sort((x, y) => x - y);
    const b = [...arr2].sort((x, y) => x - y);
    let i = 0, count = 0;
    for (const y of b) {
        while (i < a.length && a[i] < y - d) {
            i++;
        }
        if (i < a.length && a[i] <= y) {
            count++;
            i++;
        }
    }
    return count;
}
