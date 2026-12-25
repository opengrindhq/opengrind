function findSubstringInWraparoundString(s) {
    // best[c]: the longest valid run that ends with letter c, over everything read so far.
    const best = new Array(26).fill(0);
    let run = 0;
    let previous = -1;
    for (let i = 0; i < s.length; i++) {
        const letter = s.charCodeAt(i) - 97;
        if (previous >= 0 && (letter - previous + 26) % 26 === 1) {
            run++;
        } else {
            run = 1;
        }
        const known = best[letter];
        best[letter] = Math.max(known, run);
        previous = letter;
    }
    return best.reduce((x, y) => x + y, 0);
}
