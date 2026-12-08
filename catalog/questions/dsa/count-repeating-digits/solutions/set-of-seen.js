function countRepeatingDigits(n) {
    const seen = new Set();
    let repeats = 0;
    for (const digit of String(n)) {
        if (seen.has(digit)) repeats++;
        else seen.add(digit);
    }
    return repeats;
}
