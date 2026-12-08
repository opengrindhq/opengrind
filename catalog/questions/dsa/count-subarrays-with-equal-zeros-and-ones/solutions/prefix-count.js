function countEqualSubarrays(arr) {
    const seen = new Map([[0, 1]]);
    let balance = 0;
    let total = 0;
    for (const x of arr) {
        balance += x === 1 ? 1 : -1;
        const before = seen.get(balance) || 0;
        total += before;
        seen.set(balance, before + 1);
    }
    return total;
}
