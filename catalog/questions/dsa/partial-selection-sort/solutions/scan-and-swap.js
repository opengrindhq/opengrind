function partialSelectionSort(nums, passes) {
    const a = nums.slice();
    for (let k = 0; k < passes; k++) {
        let smallest = k;
        for (let j = k + 1; j < a.length; j++) {
            if (a[j] < a[smallest]) smallest = j;
        }
        [a[k], a[smallest]] = [a[smallest], a[k]];
    }
    return a;
}
