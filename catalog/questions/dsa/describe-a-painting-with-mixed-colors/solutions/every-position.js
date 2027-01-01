function splitPainting(segments) {
    let lastEnd = 0;
    for (const [, end] of segments) lastEnd = Math.max(lastEnd, end);
    const painting = [];
    let before = []; // the colors on the spot just to the left
    // Spot x is the stretch from x to x + 1. Ask every segment whether it covers it.
    for (let x = 1; x < lastEnd; x++) {
        const mixed = [];
        let total = 0;
        for (const [start, end, color] of segments) {
            if (start <= x && x < end) {
                mixed.push(color);
                total += color;
            }
        }
        const same = mixed.length === before.length && mixed.every((color, i) => color === before[i]);
        if (mixed.length > 0 && same) {
            painting[painting.length - 1][1] = x + 1; // the very same colors: the piece grows
        } else if (mixed.length > 0) {
            painting.push([x, x + 1, total]);
        }
        before = mixed;
    }
    return painting;
}
