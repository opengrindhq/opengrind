function hasTrailingZeros(nums) {
    let evens = 0;
    for (const x of nums) {
        if (x % 2 === 0) evens++;
    }
    return evens >= 2;
}
