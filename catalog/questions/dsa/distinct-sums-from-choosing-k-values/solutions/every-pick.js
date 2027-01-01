function distinctSums(a, b, k) {
    const sums = new Set();

    function pick(left, soFar) {
        if (left === 0) {
            const total = soFar;
            sums.add(total);
            return;
        }
        for (const worth of [a, b]) {
            pick(left - 1, soFar + worth);
        }
    }

    pick(k, 0);
    return [...sums].sort((x, y) => x - y);
}
