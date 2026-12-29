function partialSelectionSort(nums, passes) {
    const a = nums.slice();
    for (let k = 0; k < passes; k++) {
        // Walk 1: the smallest value from position k onward.
        let least = a[k];
        for (let j = k + 1; j < a.length; j++) {
            if (a[j] < least) least = a[j];
        }
        // Walk 2: the first position from k onward that holds it.
        let place = k;
        while (a[place] !== least) place++;
        [a[k], a[place]] = [a[place], a[k]];
    }
    return a;
}
