function missingDigit(equation) {
    const [a, b, c] = equation.replace(/[/=]/g, ' ').trim().split(/\s+/);
    for (let digit = 0; digit <= 9; digit++) {
        const filled = b.replace('x', String(digit));
        if (filled[0] === '0') continue;
        if (Number(a) === Number(filled) * Number(c)) return digit;
    }
    return -1;
}
