function countSpecialPalindromes(s) {
    const n = s.length;
    let total = 0;
    for (let start = 0; start + 1 < n; start++) {
        for (let end = start + 1; end < n; end++) {
            // Every letter must match the first one, except a letter at the exact middle.
            let pos = start;
            while (pos <= end && (s[pos] === s[start] || pos - start === end - pos)) {
                pos++;
            }
            if (pos > end) {
                total++;
            }
        }
    }
    return total;
}
