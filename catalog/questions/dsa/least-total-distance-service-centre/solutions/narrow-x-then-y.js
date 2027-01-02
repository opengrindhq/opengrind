const ROUNDS = 60; // each round keeps two thirds of a range

function totalAt(positions, x, y) {
    let sum = 0;
    for (const [px, py] of positions) sum += Math.hypot(px - x, py - y);
    return sum;
}

// The smallest total for a centre anywhere on the vertical line at x.
function bestOnLine(positions, x) {
    let low = Infinity, high = -Infinity;
    for (const [, py] of positions) {
        low = Math.min(low, py);
        high = Math.max(high, py);
    }
    for (let round = 0; round < ROUNDS; round++) {
        const a = low + (high - low) / 3;
        const b = high - (high - low) / 3;
        if (totalAt(positions, x, a) <= totalAt(positions, x, b)) high = b;
        else low = a;
    }
    return totalAt(positions, x, (low + high) / 2);
}

function getMinDistSum(positions) {
    let low = Infinity, high = -Infinity;
    for (const [px] of positions) {
        low = Math.min(low, px);
        high = Math.max(high, px);
    }
    for (let round = 0; round < ROUNDS; round++) {
        const a = low + (high - low) / 3;
        const b = high - (high - low) / 3;
        if (bestOnLine(positions, a) <= bestOnLine(positions, b)) high = b;
        else low = a;
    }
    return bestOnLine(positions, (low + high) / 2);
}
