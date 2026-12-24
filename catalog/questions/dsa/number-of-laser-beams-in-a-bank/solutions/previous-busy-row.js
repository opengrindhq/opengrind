function numberOfBeams(bank) {
    let total = 0;
    let previous = 0;
    for (const row of bank) {
        let count = 0;
        for (const ch of row) {
            if (ch === "1") count++;
        }
        if (count === 0) continue;
        const beams = previous * count;
        total += beams;
        previous = count;
    }
    return total;
}
