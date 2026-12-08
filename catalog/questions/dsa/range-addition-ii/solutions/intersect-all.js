function maxCount(m, n, ops) {
    let minR = m;
    let minC = n;
    for (let i = 0; i < ops.length; i++) {
        if (ops[i][0] < minR) {
            minR = ops[i][0];
        }
        if (ops[i][1] < minC) {
            minC = ops[i][1];
        }
    }
    return minR * minC;
}
