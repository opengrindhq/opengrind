function constructRectangle(area) {
    let best = [area, 1];
    for (let width = 1; width <= area; width++) {
        const remainder = area % width;
        if (remainder === 0) {
            const length = area / width;
            if (width <= length) best = [length, width];
        }
    }
    return best;
}
