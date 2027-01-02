function missingDigit(equation) {
    const [aText, bText, cText] = equation.replace(/[/=]/g, ' ').trim().split(/\s+/);
    const a = Number(aText), c = Number(cText);
    for (let digit = 0; digit <= 9; digit++) {
        const filled = bText.replace('x', String(digit));
        if (filled[0] === '0') continue;
        const product = Number(filled) * c;
        if (product === a) return digit;
    }
    return -1;
}
