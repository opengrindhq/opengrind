/**
 * @param {number[][]} targetGrid
 * @return {boolean}
 */
function isPrintable(targetGrid) {
    let maxColour = 0;
    for (const row of targetGrid)
        for (const colour of row) maxColour = Math.max(maxColour, colour);

    const top = new Array(maxColour + 1).fill(0), bottom = new Array(maxColour + 1).fill(0);
    const left = new Array(maxColour + 1).fill(0), right = new Array(maxColour + 1).fill(0);
    const present = new Array(maxColour + 1).fill(false);
    for (let r = 0; r < targetGrid.length; r++) {
        for (let c = 0; c < targetGrid[r].length; c++) {
            const colour = targetGrid[r][c];
            if (!present[colour]) {
                present[colour] = true;
                top[colour] = bottom[colour] = r;
                left[colour] = right[colour] = c;
            } else {
                top[colour] = Math.min(top[colour], r);
                bottom[colour] = Math.max(bottom[colour], r);
                left[colour] = Math.min(left[colour], c);
                right[colour] = Math.max(right[colour], c);
            }
        }
    }

    const mustFollow = Array.from({ length: maxColour + 1 }, () => new Array(maxColour + 1).fill(false));
    const waitingOn = new Array(maxColour + 1).fill(0);
    for (let colour = 0; colour <= maxColour; colour++) {
        if (!present[colour]) continue;
        for (let r = top[colour]; r <= bottom[colour]; r++)
            for (let c = left[colour]; c <= right[colour]; c++) {
                const other = targetGrid[r][c];
                if (other !== colour && !mustFollow[colour][other]) {
                    mustFollow[colour][other] = true;
                    waitingOn[other]++;
                }
            }
    }

    const ready = [];
    let total = 0;
    for (let colour = 0; colour <= maxColour; colour++) {
        if (!present[colour]) continue;
        total++;
        if (waitingOn[colour] === 0) ready.push(colour);
    }
    let printed = 0;
    while (ready.length > 0) {
        const colour = ready.pop();
        printed++;
        for (let other = 0; other <= maxColour; other++)
            if (mustFollow[colour][other] && --waitingOn[other] === 0) ready.push(other);
    }
    return printed === total;
}
