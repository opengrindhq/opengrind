function minCost(houses) {
    const left = houses.slice(); // below zero: money still to move, above zero: room still free
    let total = 0;
    let white = 0;
    for (let black = 0; black < left.length; black++) {
        while (left[black] < 0) {
            while (left[white] <= 0) white++;
            const units = Math.min(-left[black], left[white]);
            const distance = Math.abs(white - black);
            const cost = units * distance;
            left[black] += units;
            left[white] -= units;
            total += cost;
        }
    }
    return total;
}
