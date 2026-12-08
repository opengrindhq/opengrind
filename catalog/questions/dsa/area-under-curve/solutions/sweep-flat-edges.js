function areaUnderCurve(xs, ys) {
    let total = 0;
    for (let i = 0; i + 1 < xs.length; i++) {
        total += (xs[i + 1] - xs[i]) * ys[i];
    }
    return total;
}
