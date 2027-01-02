function finalX(start, props) {
    let x = start;
    let top = 0;
    for (const [, y1, , y2] of props) top = Math.max(top, y1, y2);
    top++;  // above every prop
    while (true) {
        let best = -1, bestNum = 0, bestDen = 1;
        for (let i = 0; i < props.length; i++) {
            const [x1, y1, x2, y2] = props[i];
            if (x < x1 || x > x2) continue;
            const den = x2 - x1;
            const num = y1 * den + (y2 - y1) * (x - x1);
            if (num >= top * den) continue;  // at or above the object
            if (best < 0 || num * bestDen > bestNum * den) {
                best = i;
                bestNum = num;
                bestDen = den;
            }
        }
        if (best < 0) return x;
        const [x1, y1, x2, y2] = props[best];
        if (y1 <= y2) {
            x = x1;
            top = y1;
        } else {
            x = x2;
            top = y2;
        }
    }
}
