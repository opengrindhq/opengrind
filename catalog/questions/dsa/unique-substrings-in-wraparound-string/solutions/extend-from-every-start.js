function findSubstringInWraparoundString(s) {
    const n = s.length;
    // seen[c][k]: a valid piece of length k ending with letter c has been found.
    const seen = Array.from({ length: 26 }, () => new Uint8Array(n + 1));
    let total = 0;
    for (let start = 0; start < n; start++) {
        for (let end = start; end < n; end++) {
            const ch = s.charCodeAt(end);
            let follows = true;
            if (end > start) {
                const before = s.charCodeAt(end - 1);
                follows = (ch - before + 26) % 26 === 1;
            }
            if (!follows) {
                break;
            }
            const letter = ch - 97;
            const length = end - start + 1;
            const found = seen[letter][length] === 1;
            if (!found) {
                seen[letter][length] = 1;
                total++;
            }
        }
    }
    return total;
}
