function depthSum(items) {
    const total = (xs, d) => xs.reduce((sum, x) => sum + (x.isInteger() ? x.getInteger() * d : total(x.getList(), d + 1)), 0);
    return total(items, 1);
}
