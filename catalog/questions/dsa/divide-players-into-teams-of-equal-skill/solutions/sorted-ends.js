function dividePlayers(skill) {
    const sorted = skill.slice().sort((a, b) => a - b);
    const n = sorted.length;
    const target = sorted[0] + sorted[n - 1];
    let total = 0;
    for (let i = 0; i < n / 2; i++) {
        const a = sorted[i], b = sorted[n - 1 - i];
        if (a + b !== target) return -1;
        total += a * b;
    }
    return total;
}
