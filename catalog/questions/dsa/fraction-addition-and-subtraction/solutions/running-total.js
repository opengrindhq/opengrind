function fractionAddition(expression) {
    const gcd = (a, b) => (b === 0 ? a : gcd(b, a % b));
    let num = 0, den = 1;
    for (const m of expression.matchAll(/([+-]?)(\d+)\/(\d+)/g)) {
        const n = Number(m[2]) * (m[1] === '-' ? -1 : 1);
        const d = Number(m[3]);
        num = num * d + n * den;
        den *= d;
        const g = gcd(Math.abs(num), den);
        num /= g;
        den /= g;
    }
    return `${num}/${den}`;
}
