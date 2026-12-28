function isZeroArray(nums, queries) {
    const values = [...nums];
    for (const [l, r] of queries) {
        for (let i = l; i <= r; i++) {
            if (values[i] > 0) values[i] -= 1;
        }
    }
    return values.every((v) => v === 0);
}
