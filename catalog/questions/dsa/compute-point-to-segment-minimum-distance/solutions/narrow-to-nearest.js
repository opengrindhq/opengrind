function pointSegmentDistance(px, py, ax, ay, bx, by) {
    const distanceAt = (fraction) => {
        const x = ax + fraction * (bx - ax);
        const y = ay + fraction * (by - ay);
        return Math.hypot(px - x, py - y);
    };

    let left = 0, right = 1;
    for (let round = 0; round < 100; round++) {
        const third = (right - left) / 3;
        const first = left + third;
        const second = right - third;
        if (distanceAt(first) < distanceAt(second)) right = second;
        else left = first;
    }
    return distanceAt((left + right) / 2);
}
