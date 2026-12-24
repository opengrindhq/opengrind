function numberOfBeams(bank) {
    const counts = new Array(bank.length).fill(0);
    // Every device as [row, column], from the top row down.
    const devices = [];
    for (let r = 0; r < bank.length; r++) {
        for (let c = 0; c < bank[r].length; c++) {
            if (bank[r][c] === "1") {
                counts[r]++;
                devices.push([r, c]);
            }
        }
    }
    let total = 0;
    for (let a = 0; a < devices.length; a++) {
        const r1 = devices[a][0];
        const partners = [];
        for (let b = a + 1; b < devices.length; b++) {
            const r2 = devices[b][0];
            if (r1 !== r2 && !blocked(counts, r1, r2)) partners.push(devices[b]);
        }
        total += partners.length;
    }
    return total;
}

function blocked(counts, r1, r2) {
    for (let r = r1 + 1; r < r2; r++) {
        if (counts[r] > 0) return true;
    }
    return false;
}
