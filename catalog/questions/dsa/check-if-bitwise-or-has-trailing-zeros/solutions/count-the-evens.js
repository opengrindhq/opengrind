function hasTrailingZeros(nums) {
    let evens = 0;
    for (const x of nums) {
        const last = x % 2;
        if (last === 0) evens++;
    }
    return evens >= 2;
}
