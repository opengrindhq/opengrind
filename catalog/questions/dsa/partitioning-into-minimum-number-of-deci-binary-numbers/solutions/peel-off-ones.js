function minPartitions(n) {
    let digits = Array.from(n, Number);
    let rounds = 0;
    while (digits.some((d) => d > 0)) {
        const piece = digits.map((d) => (d > 0 ? 1 : 0));
        digits = digits.map((d, i) => d - piece[i]);
        rounds++;
    }
    return rounds;
}
