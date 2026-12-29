function minStabs(n) {
    if (n === 0) return 0;
    let rest = minStabs(n - 1);
    for (let d = 2; d * d <= n; d++) {
        if (n % d === 0) {
            const larger = n / d;
            rest = Math.min(rest, minStabs(larger));
        }
    }
    const fewest = rest + 1;
    return fewest;
}
