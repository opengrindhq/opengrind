function countSubsets(values, low, high) {
    const half = Math.floor(values.length / 2);
    const left = subsetSums(values.slice(0, half));
    const right = subsetSums(values.slice(half)).sort((a, b) => a - b);
    let total = 0;
    for (const s of left) {
        const least = low - s, most = high - s;
        const first = lowerBound(right, least);
        const past = upperBound(right, most);
        const matches = past - first;
        total += matches;
    }
    return total;
}

function subsetSums(items) {
    const sums = [0];
    for (const x of items) {
        const m = sums.length;
        for (let i = 0; i < m; i++) sums.push(sums[i] + x);
    }
    return sums;
}

function lowerBound(a, x) {
    let lo = 0, hi = a.length;
    while (lo < hi) {
        const mid = (lo + hi) >> 1;
        if (a[mid] < x) lo = mid + 1; else hi = mid;
    }
    return lo;
}

function upperBound(a, x) {
    let lo = 0, hi = a.length;
    while (lo < hi) {
        const mid = (lo + hi) >> 1;
        if (a[mid] <= x) lo = mid + 1; else hi = mid;
    }
    return lo;
}
