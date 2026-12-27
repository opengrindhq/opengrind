/**
 * @param {number[][]} targetGrid
 * @return {boolean}
 */
function isPrintable(targetGrid) {
    const rows = targetGrid.length, cols = targetGrid[0].length;
    let maxColour = 0;
    for (const row of targetGrid)
        for (const colour of row) maxColour = Math.max(maxColour, colour);

    // The smallest rectangle that holds every cell of each colour. bottom stays -1 for a colour not in the grid.
    const top = new Array(maxColour + 1).fill(rows), bottom = new Array(maxColour + 1).fill(-1);
    const left = new Array(maxColour + 1).fill(cols), right = new Array(maxColour + 1).fill(-1);
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            const colour = targetGrid[r][c];
            top[colour] = Math.min(top[colour], r);
            bottom[colour] = Math.max(bottom[colour], r);
            left[colour] = Math.min(left[colour], c);
            right[colour] = Math.max(right[colour], c);
        }
    }
    const colours = [];
    for (let colour = 0; colour <= maxColour; colour++)
        if (bottom[colour] >= 0) colours.push(colour);

    // [under, over]: over shows inside under's rectangle, so under is printed before over. Each fact once.
    const arrows = [];
    for (const under of colours) {
        const inside = new Set();
        for (let r = top[under]; r <= bottom[under]; r++) {
            for (let c = left[under]; c <= right[under]; c++) {
                const over = targetGrid[r][c];
                if (over !== under && !inside.has(over)) {
                    inside.add(over);
                    arrows.push([under, over]);
                }
            }
        }
    }

    const after = Array.from({ length: maxColour + 1 }, () => []); // the colours that wait for each one
    const waitingOn = new Array(maxColour + 1).fill(0); // how many colours each one still waits for
    for (const [first, later] of arrows) {
        after[first].push(later);
        waitingOn[later]++;
    }

    // Print a colour that waits for nothing, then release the colours it held back.
    const ready = colours.filter((colour) => waitingOn[colour] === 0);
    let printed = 0;
    while (ready.length > 0) {
        const layer = ready.pop();
        printed++;
        for (const later of after[layer])
            if (--waitingOn[later] === 0) ready.push(later);
    }
    return printed === colours.length;
}
