function decrypt(code, k) {
    const n = code.length;
    const result = new Array(n).fill(0);
    if (k === 0) return result;
    const size = Math.abs(k);
    // The first run: the k numbers after position 0, or the |k| numbers before it.
    let start = k > 0 ? 1 : n + k;
    let total = 0;
    for (let j = 0; j < size; j++) total += code[(start + j) % n];
    for (let i = 0; i < n; i++) {
        const first = start % n;
        const last = (start + size - 1) % n;
        result[i] = total;
        // Move the run one position: the number after its last one joins, and its first one leaves.
        const joins = code[(last + 1) % n];
        const leaves = code[first];
        total += joins - leaves;
        start++;
    }
    return result;
}
