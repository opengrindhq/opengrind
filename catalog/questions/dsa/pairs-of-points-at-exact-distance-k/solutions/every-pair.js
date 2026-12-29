function countPairs(coordinates, k) {
    let total = 0;
    for (let i = 0; i < coordinates.length - 1; i++) {
        const [x1, y1] = coordinates[i];
        for (let j = i + 1; j < coordinates.length; j++) {
            const [x2, y2] = coordinates[j];
            const xPart = x1 ^ x2;
            const yPart = y1 ^ y2;
            const distance = xPart + yPart;
            if (distance === k) total++;
        }
    }
    return total;
}
