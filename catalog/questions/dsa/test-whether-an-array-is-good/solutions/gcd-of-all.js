function isGoodArray(nums) {
    let common = 0;
    for (const x of nums) {
        let a = x, b = common;
        while (b > 0) {
            const times = Math.floor(a / b);
            const left = a - times * b;
            a = b;
            b = left;
        }
        common = a;
    }
    return common === 1;
}
