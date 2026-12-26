function findTheDistanceValue(arr1, arr2, d) {
    let count = 0;
    for (const x of arr1) {
        let clear = true;
        for (const y of arr2) {
            const gap = Math.abs(x - y);
            // One entry within d settles this value, so the rest need no measuring.
            if (gap <= d) {
                clear = false;
                break;
            }
        }
        if (clear) count++;
    }
    return count;
}
