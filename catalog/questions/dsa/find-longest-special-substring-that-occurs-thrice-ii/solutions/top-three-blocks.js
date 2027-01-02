function maximumLength(s) {
    const n = s.length;
    // For each letter, the three longest blocks seen so far, longest first.
    const tops = Array.from({ length: 26 }, () => [0, 0, 0]);
    let start = 0;
    while (start < n) {
        const letter = s[start];
        let end = start;
        while (end < n && s[end] === letter) end++;
        let length = end - start;
        const top = tops[letter.charCodeAt(0) - 97];
        // Put the block in its place; the shorter one moves down, and a fourth drops out.
        for (let p = 0; p < 3; p++) {
            if (length > top[p]) [top[p], length] = [length, top[p]];
        }
        start = end;
    }
    let best = -1;
    for (const [longest, second, third] of tops) {
        // Three copies in one block, two and one, or one in each of three blocks.
        for (const k of [longest - 2, Math.min(longest - 1, second), third]) {
            if (k >= 1) best = Math.max(best, k);
        }
    }
    return best;
}
