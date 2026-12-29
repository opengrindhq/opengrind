function minAnagramLength(s) {
    const n = s.length;
    for (let length = 1; length <= n; length++) {
        if (n % length !== 0) continue;
        // Sort each piece and compare it with the sorted first piece.
        const first = [...s.slice(0, length)].sort().join("");
        let ok = true;
        for (let start = length; start < n && ok; start += length) {
            const piece = [...s.slice(start, start + length)].sort().join("");
            ok = piece === first;
        }
        if (ok) return length;
    }
    return n;
}
