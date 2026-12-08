function countArrangement(n) {
    // ways[mask]: how many ways to fill the first positions with exactly the numbers in mask.
    // Bit v - 1 of mask is set when number v is already placed.
    const ways = new Array(1 << n).fill(0);
    ways[0] = 1;
    for (let mask = 0; mask < (1 << n); mask++) {
        if (ways[mask] === 0) continue;
        let pos = 1;  // the next position to fill: one more than the count of placed numbers
        for (let m = mask; m > 0; m &= m - 1) pos++;
        if (pos > n) continue;
        for (let v = 1; v <= n; v++) {
            const bit = 1 << (v - 1);
            if ((mask & bit) === 0 && (v % pos === 0 || pos % v === 0)) {
                ways[mask | bit] += ways[mask];
            }
        }
    }
    return ways[(1 << n) - 1];
}
