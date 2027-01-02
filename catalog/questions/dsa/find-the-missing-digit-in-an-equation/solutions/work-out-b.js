function missingDigit(equation) {
    const [aText, bText, cText] = equation.replace(/[/=]/g, ' ').trim().split(/\s+/);
    const b = Math.floor(Number(aText) / Number(cText));
    const bDigits = String(b);
    for (let place = 0; place < bText.length; place++) {
        if (bText[place] === 'x') return Number(bDigits[place]);
    }
    return -1;
}
