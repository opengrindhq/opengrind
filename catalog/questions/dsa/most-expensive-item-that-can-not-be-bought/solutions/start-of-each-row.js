function largestUnbuyablePrice(first, second) {
    const starts = new Array(first).fill(0);
    for (let copies = 1; copies < first; copies++) {
        const price = copies * second;
        const row = price % first;
        starts[row] = price;
    }
    return Math.max(...starts) - first;
}
