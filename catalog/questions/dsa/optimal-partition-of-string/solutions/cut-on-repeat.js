function partitionString(s) {
    let pieces = 1;
    let seen = new Set();
    for (const letter of s) {
        if (seen.has(letter)) {
            // The letter that repeats opens the next piece, so it goes into the new set.
            pieces++;
            seen = new Set();
        }
        seen.add(letter);
    }
    return pieces;
}
