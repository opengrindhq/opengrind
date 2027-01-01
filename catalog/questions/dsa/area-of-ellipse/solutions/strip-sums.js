function stripSum(a, b, strips) {
    const width = 2 * a / strips;
    let heights = 0;
    for (let i = 0; i < strips; i++) {
        // How far along the strip's middle is: -1 at the left tip, 0 at the centre, 1 at the right tip.
        const across = (2 * i + 1) / strips - 1;
        const height = 2 * b * Math.sqrt(1 - across * across);
        heights += height;
    }
    return width * heights;
}

function areaOfEllipse(a, b) {
    let strips = 4;
    let area = stripSum(a, b, strips);
    let change = area;
    let limit = area * 1e-6;
    while (change > limit) {
        strips *= 4;
        const finer = stripSum(a, b, strips);
        change = Math.abs(area - finer);
        area = finer;
        limit = area * 1e-6;
    }
    return area;
}
