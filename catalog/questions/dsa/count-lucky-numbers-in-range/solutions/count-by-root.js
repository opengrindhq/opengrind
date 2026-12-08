function countLuckyNumbers(l, r) {
    const upTo = (n) => {
        if (n <= 0) return 0;
        let s = Math.floor(Math.sqrt(n));
        while (s * s > n) s--;
        while ((s + 1) * (s + 1) <= n) s++;
        let total = 3 * (s - 1);
        for (const x of [s * s, s * s + s, s * s + 2 * s]) {
            if (x <= n) total++;
        }
        return total;
    };
    return upTo(r) - upTo(l - 1);
}
