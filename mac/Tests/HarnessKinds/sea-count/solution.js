function countShips(sea, topRight, bottomLeft) {
    if (topRight[0] < bottomLeft[0] || topRight[1] < bottomLeft[1] || !sea.hasShips(topRight, bottomLeft)) return 0;
    if (topRight[0] === bottomLeft[0] && topRight[1] === bottomLeft[1]) return 1;
    const mx = Math.floor((topRight[0] + bottomLeft[0]) / 2);
    const my = Math.floor((topRight[1] + bottomLeft[1]) / 2);
    return countShips(sea, [mx, my], bottomLeft)
        + countShips(sea, topRight, [mx + 1, my + 1])
        + countShips(sea, [mx, topRight[1]], [bottomLeft[0], my + 1])
        + countShips(sea, [topRight[0], my], [mx + 1, bottomLeft[1]]);
}
