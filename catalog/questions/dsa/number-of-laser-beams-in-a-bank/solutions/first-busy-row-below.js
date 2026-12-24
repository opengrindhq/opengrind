function numberOfBeams(bank) {
    const counts = [];
    for (const row of bank) {
        let devices = 0;
        for (const ch of row) {
            if (ch === "1") devices++;
        }
        counts.push(devices);
    }
    let total = 0;
    for (let i = 0; i < counts.length; i++) {
        const count = counts[i];
        if (count === 0) continue;
        // The first busy row below blocks every beam that would go past it.
        for (let j = i + 1; j < counts.length; j++) {
            if (counts[j] > 0) {
                const beams = count * counts[j];
                total += beams;
                break;
            }
        }
    }
    return total;
}
