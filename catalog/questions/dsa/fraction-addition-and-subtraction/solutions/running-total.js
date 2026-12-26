function fractionAddition(expression) {
    const gcd = (a, b) => (b === 0 ? a : gcd(b, a % b));
    let totalTop = 0, totalBottom = 1;
    for (const m of expression.matchAll(/([+-]?)(\d+)\/(\d+)/g)) {
        const n = Number(m[2]) * (m[1] === '-' ? -1 : 1);
        const d = Number(m[3]);
        // The sum over one shared bottom, before it is reduced.
        const sumTop = totalTop * d + n * totalBottom;
        const sumBottom = totalBottom * d;
        const g = gcd(Math.abs(sumTop), sumBottom);
        totalTop = sumTop / g;
        totalBottom = sumBottom / g;
    }
    return `${totalTop}/${totalBottom}`;
}
