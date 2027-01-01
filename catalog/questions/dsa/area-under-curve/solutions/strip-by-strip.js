function areaUnderCurve(xs, ys) {
    let total = 0;
    let i = 0;
    for (let x = xs[0]; x < xs[xs.length - 1]; x++) {
        // Step past every edge that ends at or before this strip.
        while (xs[i + 1] <= x) {
            i++;
        }
        const height = ys[i];
        total += height;
    }
    return total;
}
