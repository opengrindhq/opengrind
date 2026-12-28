function minSubsetForMaxOr(arr) {
    // OR-ing in one more number never removes a bit, so the largest OR takes every number.
    let total = 0;
    for (const x of arr) total |= x;
    const n = arr.length;

    // Can some `left` more numbers, from position `start` on, take the OR from `value` to `total`?
    function reaches(start, left, value) {
        if (left === 0) return value === total;
        for (let i = start; i + left <= n; i++) {
            if (reaches(i + 1, left - 1, value | arr[i])) return true;
        }
        return false;
    }

    // Every group of one size is tried before any larger group, so the first to reach total is the smallest.
    for (let size = 0; size <= n; size++) {
        if (reaches(0, size, 0)) return size;
    }
    return n;
}
