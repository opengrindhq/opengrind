function areaOfEllipse(a, b) {
    let area = Math.PI; // a circle of radius 1
    for (const stretch of [a, b]) {
        area *= stretch;
    }
    return area;
}
