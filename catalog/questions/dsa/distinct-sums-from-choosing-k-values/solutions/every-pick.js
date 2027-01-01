function distinctSums(a, b, k) {
    const totals = [];

    function pick(left, soFar) {
        if (left === 0) {
            const total = soFar;
            totals.push(total);
            return;
        }
        for (const worth of [a, b]) {
            pick(left - 1, soFar + worth);
        }
    }

    pick(k, 0);
    return [...new Set(totals)].sort((x, y) => x - y);
}
