function canReach(x, y) {
    return (x === y || (y > x && y % 2 === 0)) ? 1 : 0;
}
