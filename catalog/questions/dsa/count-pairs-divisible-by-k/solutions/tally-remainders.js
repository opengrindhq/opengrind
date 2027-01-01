function countPairs(arr, k) {
    const seen = new Map(); // remainder -> how many earlier values leave it
    let total = 0;
    for (const x of arr) {
        const r = x % k;
        const need = (k - r) % k; // the outer % k turns k into 0 when r is 0
        const partners = seen.get(need) || 0;
        total += partners;
        seen.set(r, (seen.get(r) || 0) + 1);
    }
    return total;
}
