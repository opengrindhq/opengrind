function numberOfChild(n, k) {
    let child = 0, step = 1;
    for (let second = 1; second <= k; second++) {
        child += step;
        if (child === 0 || child === n - 1) {
            step = -step;
        }
    }
    return child;
}
