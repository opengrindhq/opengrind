function maxValue(n, index, maxSum) {
    // The smallest total with v at index.
    function minSum(v) {
        let total = BigInt(v);
        const vBig = BigInt(v);
        const leftCount = BigInt(index);
        if (vBig - 1n >= leftCount) {
            total += (vBig - 1n + vBig - leftCount) * leftCount / 2n;
        } else {
            const ones = leftCount - (vBig - 1n);
            total += vBig * (vBig - 1n) / 2n + ones;
        }

        const rightCount = BigInt(n - 1 - index);
        if (vBig - 1n >= rightCount) {
            total += (vBig - 1n + vBig - rightCount) * rightCount / 2n;
        } else {
            const ones = rightCount - (vBig - 1n);
            total += vBig * (vBig - 1n) / 2n + ones;
        }
        return total;
    }

    let v = 1n;
    const maxBig = BigInt(maxSum);
    while (true) {
        const tried = v + 1n;
        const needed = minSum(tried);
        if (needed > maxBig) break;
        v = tried;
    }
    return Number(v);
}
