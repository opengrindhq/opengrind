function maxLength(arr) {
    let best = 0;
    const n = arr.length;
    for (let mask = 0; mask < 1 << n; mask++) { // each bit of mask says whether one word is taken
        const joined = arr.filter((_, i) => (mask >> i) & 1).join("");
        const letters = new Set(joined);
        // As many different letters as letters: nothing repeats.
        if (letters.size === joined.length) best = Math.max(best, joined.length);
    }
    return best;
}
