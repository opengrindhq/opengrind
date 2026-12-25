function punishmentNumber(n) {
    let total = 0;
    for (let i = 1; i <= n; i++) {
        if (splitsTo(String(i * i), i)) total += i * i;
    }
    return total;
}

function splitsTo(digits, target) {
    const last = digits.length - 1;
    // Bit k of the mask says whether to cut after digit k; the last digit always ends a piece.
    for (let mask = 0; mask < (1 << last); mask++) {
        let added = 0;
        let piece = 0;
        for (let k = 0; k <= last; k++) {
            piece = piece * 10 + Number(digits[k]);
            if (k === last || ((mask >> k) & 1)) {
                added += piece;
                piece = 0;
            }
        }
        if (added === target) return true;
    }
    return false;
}
