function minimumCost(m, n, horizontalCut, verticalCut) {
    const horizontal = [...horizontalCut].sort((a, b) => b - a);
    const vertical = [...verticalCut].sort((a, b) => b - a);
    let hStrips = 1, vStrips = 1;
    let i = 0, j = 0, total = 0;
    while (i < horizontal.length || j < vertical.length) {
        if (j === vertical.length || (i < horizontal.length && horizontal[i] >= vertical[j])) {
            total += horizontal[i] * vStrips;
            hStrips++;
            i++;
        } else {
            total += vertical[j] * hStrips;
            vStrips++;
            j++;
        }
    }
    return total;
}
