function gcd(a, b) {
    while (b !== 0) [a, b] = [b, a % b];
    return a;
}

function coprimePrimeSums(n) {
    const s = new Array(n + 1).fill(0);
    for (let m = 1; m <= n; m++) {
        let rest = m;
        for (let p = 2; p <= m; p++) {
            if (rest % p !== 0) continue;
            while (rest % p === 0) rest /= p;
            const x = m / p;
            const last = x + 1;
            let c = 0;
            for (let k = 1; k <= last; k++) {
                if (gcd(k, x) === 1) c++;
            }
            s[m] += c;
        }
    }
    return s.slice(1);
}
