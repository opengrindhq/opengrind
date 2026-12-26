function meanMedianMode(nums) {
    const gcd = (a, b) => {
        while (b) {
            [a, b] = [b, a % b];
        }
        return a;
    };
    const n = nums.length;
    const total = nums.reduce((acc, x) => acc + x, 0);
    const s = nums.slice().sort((a, b) => a - b);
    const g = gcd(total, n);
    let medP, medQ;
    if (n % 2 === 1) {
        medP = s[Math.floor(n / 2)];
        medQ = 1;
    } else {
        const pair = s[n / 2 - 1] + s[n / 2];
        const h = gcd(pair, 2);
        medP = pair / h;
        medQ = 2 / h;
    }
    let bestMode = s[0], bestCount = 0;
    // Brute force: count each different value by reading the whole list.
    for (const x of new Set(s)) {
        let count = 0;
        for (const y of nums) {
            if (y === x) count++;
        }
        if (count > bestCount) {
            bestCount = count;
            bestMode = x;
        }
    }
    return [total / g, n / g, medP, medQ, bestMode];
}
