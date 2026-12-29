function numTimesAllBlue(flips) {
    const n = flips.length;
    const row = new Array(n + 1).fill(0);
    let count = 0;
    for (let step = 1; step <= n; step++) {
        const position = flips[step - 1];
        row[position] = 1;
        let linedUp = true;
        for (let bit = 1; bit <= step; bit++) {
            if (row[bit] === 0) {
                linedUp = false;
                break;
            }
        }
        if (linedUp) count++;
    }
    return count;
}
