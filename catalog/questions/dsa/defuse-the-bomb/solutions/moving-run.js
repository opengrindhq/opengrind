function decrypt(code, k) {
    const n = code.length;
    const result = new Array(n).fill(0);
    if (k === 0) return result;
    const size = Math.abs(k);
    // The first run: the k entries after position 0, or the |k| entries before it.
    let start = k > 0 ? 1 : n + k;
    let total = 0;
    for (let j = 0; j < size; j++) total += code[(start + j) % n];
    for (let i = 0; i < n; i++) {
        result[i] = total;
        // Slide the run one step: the entry at its left end leaves, and the entry after its right end joins.
        total += code[(start + size) % n] - code[start % n];
        start++;
    }
    return result;
}
