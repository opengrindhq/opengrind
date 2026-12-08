function countShips(sea, topRight, bottomLeft) {
    // The rectangle with corners (x1, y1) and (x2, y2), both included.
    const countIn = (x2, y2, x1, y1) => {
        if (x1 > x2 || y1 > y2) return 0;
        if (!sea.hasShips([x2, y2], [x1, y1])) return 0;
        if (x1 === x2 && y1 === y2) return 1;
        const mx = Math.floor((x1 + x2) / 2);
        const my = Math.floor((y1 + y2) / 2);
        return countIn(mx, my, x1, y1)
            + countIn(x2, my, mx + 1, y1)
            + countIn(mx, y2, x1, my + 1)
            + countIn(x2, y2, mx + 1, my + 1);
    };
    return countIn(topRight[0], topRight[1], bottomLeft[0], bottomLeft[1]);
}
