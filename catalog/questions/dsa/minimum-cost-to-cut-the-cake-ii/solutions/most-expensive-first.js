function minimumCost(m, n, horizontalCut, verticalCut) {
    const horizontal = [...horizontalCut].sort((a, b) => b - a);
    const vertical = [...verticalCut].sort((a, b) => b - a);
    let hStrips = 1, vStrips = 1;
    let i = 0, j = 0, total = 0;
    while (i < horizontal.length || j < vertical.length) {
        let price, pieces;
        if (j === vertical.length || (i < horizontal.length && horizontal[i] >= vertical[j])) {
            // A horizontal line is cut once in every vertical strip.
            price = horizontal[i];
            pieces = vStrips;
            hStrips++;
            i++;
        } else {
            // A vertical line is cut once in every horizontal strip.
            price = vertical[j];
            pieces = hStrips;
            vStrips++;
            j++;
        }
        const cost = price * pieces;
        total += cost;
    }
    return total;
}
