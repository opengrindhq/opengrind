function drawDiamonds(cases) {
    const out = [];
    for (const [r, c, s] of cases) {
        const page = [];
        for (let y = 0; y < r * 2 * s; y++) page.push(new Array(c * 2 * s).fill('e'));
        for (let row = 0; row < r; row++) {
            for (let cell = 0; cell < c; cell++) {
                const top = row * 2 * s;
                const left = cell * 2 * s;
                for (let k = 0; k < s; k++) {
                    const upper = top + k;
                    const upperLeft = left + s - 1 - k;
                    const upperRight = left + s + k;
                    page[upper][upperLeft] = '/';
                    page[upper][upperRight] = '\\';
                    for (let x = upperLeft + 1; x < upperRight; x++) page[upper][x] = 'o';
                    const lower = top + s + k;
                    const lowerLeft = left + k;
                    const lowerRight = left + 2 * s - 1 - k;
                    page[lower][lowerLeft] = '\\';
                    page[lower][lowerRight] = '/';
                    for (let x = lowerLeft + 1; x < lowerRight; x++) page[lower][x] = 'o';
                }
            }
        }
        for (const line of page) out.push(line.join(''));
    }
    return out;
}
