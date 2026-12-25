function findSpecialInteger(arr) {
    // Counts each distinct value by reading the whole array. Correct, but slow on long arrays.
    const needed = arr.length / 4;
    for (const value of new Set(arr)) {
        let count = 0;
        for (const x of arr) {
            if (x === value) count++;
        }
        if (count > needed) return value;
    }
    return -1;
}
