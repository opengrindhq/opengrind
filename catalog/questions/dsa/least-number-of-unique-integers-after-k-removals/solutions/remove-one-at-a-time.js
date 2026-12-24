function findLeastNumOfUniqueInts(arr, k) {
    const counts = new Map();
    for (const x of arr) {
        counts.set(x, (counts.get(x) || 0) + 1);
    }
    for (let removal = 0; removal < k; removal++) {
        let cheapest = 0;
        let fewest = Infinity;
        for (const [value, copies] of counts) {
            if (copies < fewest) {
                cheapest = value;
                fewest = copies;
            }
        }
        const left = fewest - 1;
        counts.set(cheapest, left);
        if (left === 0) {
            counts.delete(cheapest);
        }
    }
    return counts.size;
}
