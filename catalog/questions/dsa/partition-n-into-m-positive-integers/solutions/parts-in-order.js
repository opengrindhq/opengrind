function partitionIntoParts(n, m) {
    const out = [];
    const current = [];
    function build(remaining, partsLeft, smallest) {
        if (partsLeft === 0) {
            if (remaining === 0) out.push(current.slice());
            return;
        }
        for (let p = smallest; p <= Math.floor(remaining / partsLeft); p++) {
            current.push(p);
            build(remaining - p, partsLeft - 1, p);
            current.pop();
        }
    }
    build(n, m, 1);
    return out;
}
