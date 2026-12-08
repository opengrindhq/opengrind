function countPairs(arr, k) {
    const seen = new Map();
    let total = 0;
    for (const x of arr) {
        const r = x % k;
        const need = (k - r) % k;
        total += seen.get(need) || 0;
        seen.set(r, (seen.get(r) || 0) + 1);
    }
    return total;
}
