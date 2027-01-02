function countEvens(nums) {
    const evens = [];
    for (const x of nums) {
        if (x % 2 === 0) evens.push(x);
    }
    return evens.length;
}
