function maxSquaredIndexSum(x) {
    const order = [...x].sort((a, b) => b - a);
    let total = 0;
    for (let i = 0; i < order.length; i++) {
        const gap = order[i] - i;
        total += gap * gap;
    }
    return total;
}
