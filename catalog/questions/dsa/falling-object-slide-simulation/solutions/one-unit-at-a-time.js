function finalX(start, props) {
    let x = start;
    let y = 0;
    for (const [, y1, , y2] of props) y = Math.max(y, y1, y2);
    y++;  // above every prop
    while (y > 0) {
        const floor = y - 1;
        let best = -1, bestNum = 0, bestDen = 1;
        for (let i = 0; i < props.length; i++) {
            const [x1, y1, x2, y2] = props[i];
            if (x < x1 || x > x2) continue;
            const den = x2 - x1;
            const num = y1 * den + (y2 - y1) * (x - x1);
            if (num >= y * den || num < floor * den) continue;  // not met during this one-unit drop
            if (best < 0 || num * bestDen > bestNum * den) {
                best = i;
                bestNum = num;
                bestDen = den;
            }
        }
        if (best < 0) {
            y = floor;
            continue;
        }
        const [x1, y1, x2, y2] = props[best];
        if (y1 <= y2) {
            x = x1;
            y = y1;
        } else {
            x = x2;
            y = y2;
        }
    }
    return x;
}
