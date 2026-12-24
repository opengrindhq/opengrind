function countSetBits(n) {
    let total = 0;
    for (let i = 1; i <= n; i++) {
        const ones = i.toString(2).split("1").length - 1;
        total += ones;
    }
    return total % 1000000007;
}
