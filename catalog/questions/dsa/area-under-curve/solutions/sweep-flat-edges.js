function areaUnderCurve(xs, ys) {
    let total = 0;
    for (let i = 0; i + 1 < xs.length; i++) {
        const width = xs[i + 1] - xs[i];
        const area = width * ys[i];
        total += area;
    }
    return total;
}
