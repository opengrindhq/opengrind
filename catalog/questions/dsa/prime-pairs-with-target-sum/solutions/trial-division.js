function findPrimePairs(n) {
    // The first number from 2 up that divides v. A prime has only itself.
    function smallestDivisor(v) {
        if (v < 2) return 0; // 1 is not prime
        for (let d = 2; d * d <= v; d++) {
            if (v % d === 0) return d;
        }
        return v;
    }

    const pairs = [];
    for (let x = 1; x <= Math.floor(n / 2); x++) {
        const y = n - x;
        const xDivisor = smallestDivisor(x);
        if (xDivisor === x) {
            const yDivisor = smallestDivisor(y);
            if (yDivisor === y) pairs.push([x, y]);
        }
    }
    return pairs;
}
