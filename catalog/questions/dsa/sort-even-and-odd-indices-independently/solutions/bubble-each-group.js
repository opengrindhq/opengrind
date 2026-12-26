function sortEvenOdd(nums) {
    const result = [...nums];
    for (const [start, descending] of [[0, false], [1, true]]) {
        const group = [];
        for (let i = start; i < result.length; i += 2) {
            group.push(result[i]);
        }
        // Bubble sort the group: swap neighbours that are out of order.
        for (let end = group.length - 1; end > 0; end--) {
            for (let k = 0; k < end; k++) {
                const left = group[k], right = group[k + 1];
                const outOfOrder = descending ? left < right : left > right;
                if (outOfOrder) {
                    group[k] = right;
                    group[k + 1] = left;
                }
            }
        }
        for (let k = 0; k < group.length; k++) {
            result[start + 2 * k] = group[k];
        }
    }
    return result;
}
