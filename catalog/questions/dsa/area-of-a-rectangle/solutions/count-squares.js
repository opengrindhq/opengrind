function rectangleArea(length, breadth) {
    let area = 0;
    for (let row = 0; row < length; row++) {
        for (let column = 0; column < breadth; column++) {
            area += 1;
        }
    }
    return area;
}
