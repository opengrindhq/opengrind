function countCovered(n, xs, ys) {
    let count = 0;
    for (let i = 0; i < xs.length; i++) {
        const x = xs[i], y = ys[i];
        let west = false, east = false, south = false, north = false;
        for (let j = 0; j < xs.length; j++) {
            if (j === i) continue;
            if (ys[j] === y) {
                if (xs[j] < x) west = true;
                else east = true;
            } else if (xs[j] === x) {
                if (ys[j] < y) south = true;
                else north = true;
            }
        }
        if (west && east && south && north) count++;
    }
    return count;
}
