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

    let lo = 1n;
    let hi = BigInt(maxSum);
    let ans = 1n;
    const maxBig = BigInt(maxSum);

    while (lo <= hi) {
        const mid = (lo + hi) / 2n;
        const needed = minSum(mid);
        if (needed <= maxBig) {
            ans = mid;
            lo = mid + 1n;
        } else {
            hi = mid - 1n;
        }
    }
    return Number(ans);
}
