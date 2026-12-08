function findLeastNumOfUniqueInts(arr, k) {
    const counts = new Map();
    for (const x of arr) {
        counts.set(x, (counts.get(x) || 0) + 1);
    }
    const sizes = [...counts.values()].sort((a, b) => a - b);
    let unique = sizes.length;
    for (const size of sizes) {
        if (size > k) {
            break;
        }
        k -= size;
        unique--;
    }
    return unique;
}
