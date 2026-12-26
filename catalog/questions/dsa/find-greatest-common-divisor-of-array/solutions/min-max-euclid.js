function findGCD(nums) {
    let a = Math.min(...nums);
    let b = Math.max(...nums);
    while (b !== 0) {
        const left = a % b;
        a = b;
        b = left;
    }
    return a;
}
