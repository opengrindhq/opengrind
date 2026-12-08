function balancedStringSplit(s) {
    let pieces = 0;
    let difference = 0;
    for (const ch of s) {
        difference += ch === "L" ? 1 : -1;
        if (difference === 0) pieces++;
    }
    return pieces;
}
